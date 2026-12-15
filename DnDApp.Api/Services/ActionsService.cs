using DnDApp.Api.Data;
using DnDApp.Api.Dtos;
using DnDApp.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Services
{
    // Hibakódok az akciókhoz (a felület fordítja le)
    public static class ActionErrors
    {
        public const string ActionNotFound = "ActionNotFound";
        public const string NotPrepared = "NotPrepared";
        public const string InvalidSlot = "InvalidSlot";
        public const string NoResourceLeft = "NoResourceLeft";
        public const string ActionUsed = "ActionUsed";
        public const string BonusActionUsed = "BonusActionUsed";
        public const string ReactionUsed = "ReactionUsed";
        public const string InvalidAmmo = "InvalidAmmo";
        public const string InvalidRequest = "InvalidRequest";
    }

    // Az akciók lap: mit tud csinálni a karakter (fegyverek, spellek, képességek, tárgyak),
    // és ezek használata (action / bonus action / spellslot / darabszám levonása).
    public class ActionsService
    {
        private readonly AppDbContext _db;
        private readonly CharacterStatsService _stats;

        public ActionsService(AppDbContext db, CharacterStatsService stats)
        {
            _db = db;
            _stats = stats;
        }

        private Task<Character?> LoadAsync(int characterId) =>
            _db.Characters.WithEverything().FirstOrDefaultAsync(c => c.Id == characterId);

        // ===================== Lekérdezés =====================

        public async Task<ActionsDto?> GetAsync(int characterId, string language)
        {
            var character = await LoadAsync(characterId);
            return character == null ? null : Build(character, language);
        }

        private ActionsDto Build(Character c, string language)
        {
            var sheet = _stats.BuildSheet(c, language);
            int Mod(Ability a) => sheet.Abilities.First(x => x.Ability == a).Modifier;
            int pb = c.ProficiencyBonus;

            var equipped = c.Inventory.Items.Where(i => i.IsEquipped).ToList();
            // Nem fegyver tárgyak bónuszai (pl. egy +1 támadást adó karvédő) minden fegyverre számítanak
            var globalModifiers = equipped.Where(i => i is not Weapon).SelectMany(i => i.Modifiers).ToList();

            var actions = new List<ActionEntryDto>();

            // --- Fegyvertámadások (a felvett fegyverekből) ---
            foreach (var w in equipped.OfType<Weapon>().OrderBy(w => w.EquippedSlot))
            {
                var hand = w.EquippedSlot!.Value;
                bool offHand = EquipmentRules.IsOffHand(hand);

                // Távolsági: DEX; Finesse: a jobbik (STR vagy DEX); egyébként STR
                int abilityMod = w.IsRanged ? Mod(Ability.Dexterity)
                    : w.Properties.HasFlag(WeaponProperty.Finesse) ? Math.Max(Mod(Ability.Strength), Mod(Ability.Dexterity))
                    : Mod(Ability.Strength);

                bool proficient = CharacterStatsService.IsProficientWithWeapon(c, w);
                var modifiers = w.Modifiers.Concat(globalModifiers).ToList();

                int attackBonus = abilityMod + (proficient ? pb : 0) + Bonus(modifiers, ModifierTarget.AttackRoll);
                // Mellékkézzel (két fegyveres harc) a pozitív módosító nem adódik a sebzéshez
                int damageBonus = (offHand && abilityMod > 0 ? 0 : abilityMod) + Bonus(modifiers, ModifierTarget.DamageRoll);

                int? rangeNormal = w.IsRanged ? w.RangeNormal : (w.Properties.HasFlag(WeaponProperty.Reach) ? 10 : 5);
                int? rangeLong = w.IsRanged ? w.RangeLong : null;

                var ammo = w.AmmunitionType == null
                    ? new List<AmmoOptionDto>()
                    : c.Inventory.Items.OfType<Ammunition>()
                        .Where(a => a.AmmunitionType == w.AmmunitionType && a.Quantity > 0)
                        .Select(a => new AmmoOptionDto(a.Id, a.Name.Get(language), a.Quantity,
                            CharacterStatsService.DamageBonusDtos(a.DamageBonuses), a.Icon, a.Rarity))
                        .ToList();

                actions.Add(new ActionEntryDto(
                    "Weapon", w.Id, w.Name.Get(language), w.Icon, w.Rarity,
                    offHand ? ActionCost.BonusAction : ActionCost.Action, hand,
                    rangeNormal, rangeLong, attackBonus, null, null,
                    new DiceDto(w.DamageDiceCount, w.DamageDiceSides, damageBonus, w.DamageType), null,
                    null, null, false, null, null, ammo, w.Description.Get(language),
                    CharacterStatsService.DamageBonusDtos(w.DamageBonuses)));
            }

            // --- Fegyvertelen ütés: 1 + STR zúzó, mindenki jártas benne ---
            actions.Add(new ActionEntryDto(
                "Unarmed", null, "", "fist", Rarity.Common, ActionCost.Action, null,
                5, null, Mod(Ability.Strength) + pb, null, null,
                new DiceDto(0, 0, 1 + Mod(Ability.Strength), DamageType.Bludgeoning), null,
                null, null, false, null, null, new List<AmmoOptionDto>(), ""));

            // --- Varázslatok (cantripek + előkészítettek) ---
            foreach (var cs in c.Spells.Where(cs => cs.Spell.Level == 0 || cs.IsPrepared || cs.IsAlwaysPrepared)
                                       .OrderBy(cs => cs.Spell.Level))
            {
                int mod = Mod(CastingAbility(c, cs, sheet.Abilities));
                actions.Add(SpellEntry("Spell", cs.Spell.Id, cs.Spell, cs.Spell.Name.Get(language), mod, pb, c.TotalLevel, null, language));
            }

            // --- Tárgyak varázslatai (felvett tárgyakról, pl. egy bot Fireballja) ---
            // A viselő varázsló ability-jével (ha nincs varázsló class-a, az INT / WIS / CHA közül a legjobbal)
            int itemCastingMod = Mod(ItemCastingAbility(c, sheet.Abilities));
            foreach (var item in equipped)
            {
                foreach (var itemSpell in item.Spells.OrderBy(sp => sp.Spell.Level))
                {
                    string name = $"{itemSpell.Spell.Name.Get(language)} ({item.Name.Get(language)})";
                    actions.Add(SpellEntry("ItemSpell", itemSpell.Id, itemSpell.Spell, name, itemCastingMod, pb, c.TotalLevel,
                        itemSpell.MaxCharges != null ? ItemSpellKey(itemSpell) : null, language));
                }
            }

            // --- Képességek, amik akcióként használhatók (pl. Second Wind, Action Surge) ---
            foreach (var f in AvailableFeatures(c).Where(f => f.ActionCost != null))
            {
                actions.Add(new ActionEntryDto(
                    "Feature", f.Id, f.Name.Get(language), null, Rarity.Common, f.ActionCost!.Value, null,
                    null, null, null, null, null, null, null, null, null, false,
                    f.UsesPerRest != null ? FeatureKey(f) : null, null, new List<AmmoOptionDto>(),
                    f.Description.Get(language)));
            }

            // --- Elhasználható tárgyak (pl. gyógyital) ---
            foreach (var item in c.Inventory.Items.OfType<Consumable>().Where(i => i.Quantity > 0))
            {
                var heal = item.HealDiceCount is int hc && item.HealDiceSides is int hs
                    ? new DiceDto(hc, hs, item.HealBonus ?? 0, null) : null;
                actions.Add(new ActionEntryDto(
                    "Item", item.Id, item.Name.Get(language), item.Icon, item.Rarity, item.UseCost, null,
                    null, null, null, null, null, null, heal, null, null, false,
                    null, item.Quantity, new List<AmmoOptionDto>(), item.Description.Get(language)));
            }

            return new ActionsDto(
                c.Id, c.Name,
                c.CurrentHitPoints, sheet.MaxHitPoints, c.TemporaryHitPoints,
                c.DeathSaveSuccesses, c.DeathSaveFailures,
                sheet.Speed,
                new EconomyDto(c.ActionUsed, c.BonusActionUsed, c.ReactionUsed),
                BuildResources(c, language),
                actions);
        }

        // Erőforrások: spellslotok, pact slotok, és a pihenőnként használható képességek
        private static List<ResourceDto> BuildResources(Character c, string language)
        {
            int Used(string key) => c.ResourceUsages.FirstOrDefault(u => u.Key == key)?.Used ?? 0;
            var list = new List<ResourceDto>();

            var slots = SpellSlotRules.SpellSlots(c.Classes);
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] > 0)
                    list.Add(new ResourceDto($"slot:{i + 1}", "SpellSlot", null, i + 1, slots[i], Used($"slot:{i + 1}"), RechargeType.LongRest));
            }

            var pact = SpellSlotRules.PactSlots(c.Classes);
            if (pact is { } p)
                list.Add(new ResourceDto("pact", "PactSlot", null, p.Level, p.Count, Used("pact"), RechargeType.ShortRest));

            foreach (var f in AvailableFeatures(c).Where(f => f.UsesPerRest != null))
            {
                list.Add(new ResourceDto(FeatureKey(f), "Feature", f.Name.Get(language), null,
                    f.UsesPerRest!.Value, Used(FeatureKey(f)), f.Recharge ?? RechargeType.LongRest));
            }

            // Felvett tárgyak varázslatainak töltetei (a felhasználás a tárgyon van tárolva)
            foreach (var item in c.Inventory.Items.Where(i => i.IsEquipped))
            {
                foreach (var sp in item.Spells.Where(sp => sp.MaxCharges != null))
                {
                    list.Add(new ResourceDto(ItemSpellKey(sp), "ItemCharges",
                        $"{item.Name.Get(language)}: {sp.Spell.Name.Get(language)}", null,
                        sp.MaxCharges!.Value, sp.ChargesUsed, RechargeType.LongRest));
                }
            }

            return list;
        }

        // Faji képességek + a class képességek, amiket a szintje alapján már megkapott
        private static IEnumerable<Feature> AvailableFeatures(Character c) =>
            c.Race.Features.Select(rf => rf.Feature)
                .Concat(c.Classes.SelectMany(cl => cl.Class.Features
                    .Where(cf => cf.Level <= cl.Level && (cf.SubClassId == null || cf.SubClassId == cl.SubClassId))
                    .Select(cf => cf.Feature)));

        private static string FeatureKey(Feature f) => $"feature:{f.Id}";

        // Egy varázslat bejegyzés az akciók listájába (a saját spellekhez és a tárgyak varázslataihoz is)
        private static ActionEntryDto SpellEntry(string kind, int refId, Spell spell, string name, int castingMod,
            int proficiencyBonus, int characterLevel, string? resourceKey, string language)
        {
            int diceMultiplier = spell.ScalesWithCharacterLevel ? CantripMultiplier(characterLevel) : 1;

            var damage = spell.DamageDiceCount is int dc && spell.DamageDiceSides is int ds
                ? new DiceDto(dc * diceMultiplier, ds, spell.DamageBonus ?? 0, spell.DamageType) : null;
            // Gyógyító spelleknél (pl. Cure Wounds) a varázsló módosító is hozzáadódik
            var heal = spell.HealDiceCount is int hc && spell.HealDiceSides is int hs
                ? new DiceDto(hc, hs, castingMod, null) : null;

            int? range = spell.RangeType switch
            {
                RangeType.Feet => spell.RangeInFeet,
                RangeType.Touch => 5,
                _ => null
            };

            return new ActionEntryDto(
                kind, refId, name, null, Rarity.Common, spell.CastingCost, null,
                range, null,
                spell.IsSpellAttack ? proficiencyBonus + castingMod : null,
                spell.SaveAbility != null ? 8 + proficiencyBonus + castingMod : null, spell.SaveAbility,
                damage, heal, spell.Level, spell.AreaRadiusFeet, spell.RequiresConcentration,
                resourceKey, null, new List<AmmoOptionDto>(), spell.Description.Get(language));
        }

        private static string ItemSpellKey(ItemSpell itemSpell) => $"itemspell:{itemSpell.Id}";

        // Tárgy varázslatához: az első varázsló class ability-je, különben az INT / WIS / CHA közül a legjobb
        private static Ability ItemCastingAbility(Character c, List<AbilityDto> abilities)
        {
            var fromClass = c.Classes
                .Select(cl => cl.SubClass?.SpellcastingAbility ?? cl.Class.SpellcastingAbility)
                .FirstOrDefault(ability => ability != null);
            if (fromClass is Ability found) return found;

            return abilities
                .Where(x => x.Ability is Ability.Intelligence or Ability.Wisdom or Ability.Charisma)
                .OrderByDescending(x => x.Score).First().Ability;
        }

        // Melyik ability-vel varázsol: a spell class-ának (vagy subclass-ának) beállítása,
        // ha nincs (pl. fajból jön), akkor az INT / WIS / CHA közül a legjobb
        private static Ability CastingAbility(Character c, CharacterSpell cs, List<AbilityDto> abilities)
        {
            var classLevel = c.Classes.FirstOrDefault(cl => cl.ClassId == cs.ClassId);
            var fromClass = classLevel?.SubClass?.SpellcastingAbility ?? classLevel?.Class.SpellcastingAbility;
            if (fromClass is Ability a) return a;

            return abilities
                .Where(x => x.Ability is Ability.Intelligence or Ability.Wisdom or Ability.Charisma)
                .OrderByDescending(x => x.Score).First().Ability;
        }

        // Cantrip sebzés: 1× / 2× / 3× / 4× kocka az 1. / 5. / 11. / 17. szinttől
        private static int CantripMultiplier(int level) =>
            1 + (level >= 5 ? 1 : 0) + (level >= 11 ? 1 : 0) + (level >= 17 ? 1 : 0);

        private static int Bonus(IEnumerable<ItemModifier> modifiers, ModifierTarget target) =>
            modifiers.Where(m => m.Target == target && m.Type == ModifierType.Bonus).Sum(m => m.Value);

        // ===================== Használat =====================

        // Visszatérési érték: null = sikerült, különben hibakód. (karakter nem létezik: ActionNotFound)
        public async Task<string?> UseAsync(int characterId, UseActionRequest request)
        {
            var c = await LoadAsync(characterId);
            if (c == null) return ActionErrors.ActionNotFound;

            ActionCost cost;
            string? resourceKey = null;   // ebből fogy egy (spellslot, képesség)
            Item? consumed = null;        // ebből fogy egy darab (gyógyital, különleges lőszer)
            ItemSpell? chargedSpell = null; // tárgy varázslata, aminek a töltete fogy
            bool heals = false;

            switch (request.Kind)
            {
                case "Weapon":
                {
                    var weapon = c.Inventory.Items.OfType<Weapon>().FirstOrDefault(w => w.Id == request.RefId && w.IsEquipped);
                    if (weapon == null) return ActionErrors.ActionNotFound;
                    cost = EquipmentRules.IsOffHand(weapon.EquippedSlot!.Value) ? ActionCost.BonusAction : ActionCost.Action;

                    if (request.AmmoItemId != null)
                    {
                        var ammo = c.Inventory.Items.OfType<Ammunition>().FirstOrDefault(a =>
                            a.Id == request.AmmoItemId && a.AmmunitionType == weapon.AmmunitionType && a.Quantity > 0);
                        if (ammo == null) return ActionErrors.InvalidAmmo;
                        consumed = ammo;
                    }
                    break;
                }

                case "Unarmed":
                    cost = ActionCost.Action;
                    break;

                case "Spell":
                {
                    var cs = c.Spells.FirstOrDefault(s => s.SpellId == request.RefId);
                    if (cs == null) return ActionErrors.ActionNotFound;
                    var spell = cs.Spell;
                    if (spell.Level > 0 && !cs.IsPrepared && !cs.IsAlwaysPrepared) return ActionErrors.NotPrepared;
                    cost = spell.CastingCost;
                    heals = spell.HealDiceCount != null;

                    if (spell.Level > 0)
                    {
                        // Melyik slotból: alapból a spell saját szintjéből; magasabból = upcast
                        string key = request.SlotKey ?? $"slot:{spell.Level}";
                        var slot = BuildResources(c, "en").FirstOrDefault(r =>
                            r.Key == key && r.Kind is "SpellSlot" or "PactSlot");
                        if (slot == null || slot.SlotLevel < spell.Level) return ActionErrors.InvalidSlot;
                        if (slot.Used >= slot.Max) return ActionErrors.NoResourceLeft;
                        resourceKey = key;
                    }
                    break;
                }

                case "ItemSpell":
                {
                    var itemSpell = c.Inventory.Items.Where(i => i.IsEquipped)
                        .SelectMany(i => i.Spells).FirstOrDefault(sp => sp.Id == request.RefId);
                    if (itemSpell == null) return ActionErrors.ActionNotFound;
                    var spell = itemSpell.Spell;
                    cost = spell.CastingCost;
                    heals = spell.HealDiceCount != null;

                    if (itemSpell.MaxCharges is int maxCharges)
                    {
                        // Töltetből varázsol: nem kell hozzá spellslot
                        if (itemSpell.ChargesUsed >= maxCharges) return ActionErrors.NoResourceLeft;
                        chargedSpell = itemSpell;
                    }
                    else if (spell.Level > 0)
                    {
                        // Töltet nélkül: a saját spellslotjából
                        string key = request.SlotKey ?? $"slot:{spell.Level}";
                        var slot = BuildResources(c, "en").FirstOrDefault(r =>
                            r.Key == key && r.Kind is "SpellSlot" or "PactSlot");
                        if (slot == null || slot.SlotLevel < spell.Level) return ActionErrors.InvalidSlot;
                        if (slot.Used >= slot.Max) return ActionErrors.NoResourceLeft;
                        resourceKey = key;
                    }
                    break;
                }

                case "Feature":
                {
                    var feature = AvailableFeatures(c).FirstOrDefault(f => f.Id == request.RefId && f.ActionCost != null);
                    if (feature == null) return ActionErrors.ActionNotFound;
                    cost = feature.ActionCost!.Value;

                    if (feature.UsesPerRest != null)
                    {
                        var resource = BuildResources(c, "en").First(r => r.Key == FeatureKey(feature));
                        if (resource.Used >= resource.Max) return ActionErrors.NoResourceLeft;
                        resourceKey = resource.Key;
                    }
                    break;
                }

                case "Item":
                {
                    var item = c.Inventory.Items.OfType<Consumable>().FirstOrDefault(i => i.Id == request.RefId && i.Quantity > 0);
                    if (item == null) return ActionErrors.ActionNotFound;
                    cost = item.UseCost;
                    consumed = item;
                    heals = item.HealDiceCount != null;
                    break;
                }

                case "Basic":
                    // Általános akciók (Dash, Hide, ...): csak az action economy-t fogyasztják
                    cost = request.Cost ?? ActionCost.Action;
                    break;

                default:
                    return ActionErrors.InvalidRequest;
            }

            // Van-e még erre a körben?
            if (cost == ActionCost.Action && c.ActionUsed) return ActionErrors.ActionUsed;
            if (cost == ActionCost.BonusAction && c.BonusActionUsed) return ActionErrors.BonusActionUsed;
            if (cost == ActionCost.Reaction && c.ReactionUsed) return ActionErrors.ReactionUsed;

            // Minden rendben: levonjuk
            if (cost == ActionCost.Action) c.ActionUsed = true;
            if (cost == ActionCost.BonusAction) c.BonusActionUsed = true;
            if (cost == ActionCost.Reaction) c.ReactionUsed = true;

            if (resourceKey != null) AddUsage(c, resourceKey);
            if (chargedSpell != null) chargedSpell.ChargesUsed++;

            if (consumed != null)
            {
                consumed.Quantity--;
                if (consumed.Quantity <= 0) _db.Items.Remove(consumed);
            }

            if (heals && request.Amount is int amount && amount > 0)
                Heal(c, amount, _stats.BuildSheet(c, "en").MaxHitPoints);

            await _db.SaveChangesAsync();
            return null;
        }

        private static void AddUsage(Character c, string key)
        {
            var usage = c.ResourceUsages.FirstOrDefault(u => u.Key == key);
            if (usage == null) c.ResourceUsages.Add(new CharacterResourceUsage { Key = key, Used = 1 });
            else usage.Used++;
        }

        private static void Heal(Character c, int amount, int maxHitPoints)
        {
            // 0 HP-ról gyógyulva a halálmentők nullázódnak
            if (c.CurrentHitPoints == 0)
            {
                c.DeathSaveSuccesses = 0;
                c.DeathSaveFailures = 0;
            }
            c.CurrentHitPoints = Math.Min(maxHitPoints, c.CurrentHitPoints + amount);
        }

        // ===================== HP, halálmentők, kör, pihenés =====================

        public async Task<bool> ChangeHitPointsAsync(int characterId, HitPointChangeRequest request)
        {
            var c = await LoadAsync(characterId);
            if (c == null || request.Amount < 0) return false;

            switch (request.Mode)
            {
                case "Damage":
                {
                    int damage = request.Amount;
                    // Előbb az ideiglenes HP fogy
                    int fromTemp = Math.Min(c.TemporaryHitPoints, damage);
                    c.TemporaryHitPoints -= fromTemp;
                    damage -= fromTemp;

                    // 0 HP-n kapott sebzés: egy sikertelen halálmentő
                    if (c.CurrentHitPoints == 0 && damage > 0)
                        c.DeathSaveFailures = Math.Min(3, c.DeathSaveFailures + 1);

                    c.CurrentHitPoints = Math.Max(0, c.CurrentHitPoints - damage);
                    break;
                }
                case "Heal":
                    Heal(c, request.Amount, _stats.BuildSheet(c, "en").MaxHitPoints);
                    break;
                case "Temp":
                    // Az ideiglenes HP nem adódik össze: a nagyobbik marad
                    c.TemporaryHitPoints = Math.Max(c.TemporaryHitPoints, request.Amount);
                    break;
                default:
                    return false;
            }

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetDeathSavesAsync(int characterId, DeathSavesRequest request)
        {
            var c = await _db.Characters.FirstOrDefaultAsync(x => x.Id == characterId);
            if (c == null) return false;
            c.DeathSaveSuccesses = Math.Clamp(request.Successes, 0, 3);
            c.DeathSaveFailures = Math.Clamp(request.Failures, 0, 3);
            await _db.SaveChangesAsync();
            return true;
        }

        // Kör vége: újra van action, bonus action és reaction
        public async Task<bool> EndTurnAsync(int characterId)
        {
            var c = await _db.Characters.FirstOrDefaultAsync(x => x.Id == characterId);
            if (c == null) return false;
            c.ActionUsed = c.BonusActionUsed = c.ReactionUsed = false;
            await _db.SaveChangesAsync();
            return true;
        }

        // Rövid pihenő: a rövid pihenőre töltődő erőforrások (pl. Second Wind, Pact slotok).
        // Hosszú pihenő: minden erőforrás, teljes HP, halálmentők nullázása.
        public async Task<bool> RestAsync(int characterId, RestRequest request)
        {
            var c = await LoadAsync(characterId);
            if (c == null || request.Type is not ("Short" or "Long")) return false;

            bool isLong = request.Type == "Long";
            var shortRestKeys = BuildResources(c, "en")
                .Where(r => r.Recharge == RechargeType.ShortRest)
                .Select(r => r.Key)
                .ToHashSet();

            c.ResourceUsages.RemoveAll(u => isLong || shortRestKeys.Contains(u.Key));

            if (isLong)
            {
                // A tárgyak töltetei is visszatöltődnek
                foreach (var sp in c.Inventory.Items.SelectMany(i => i.Spells))
                    sp.ChargesUsed = 0;

                c.CurrentHitPoints = _stats.BuildSheet(c, "en").MaxHitPoints;
                c.TemporaryHitPoints = 0;
                c.DeathSaveSuccesses = 0;
                c.DeathSaveFailures = 0;
            }
            c.ActionUsed = c.BonusActionUsed = c.ReactionUsed = false;

            await _db.SaveChangesAsync();
            return true;
        }
    }
}
