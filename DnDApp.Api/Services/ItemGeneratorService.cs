using DnDApp.Api.Data;
using DnDApp.Api.Dtos;
using DnDApp.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Services
{
    public static class GeneratorErrors
    {
        public const string TemplateNotFound = "TemplateNotFound";
        public const string InventoryNotFound = "InventoryNotFound";
        public const string InvalidEnchantment = "InvalidEnchantment";
        public const string InvalidQuantity = "InvalidQuantity";
        public const string SpellNotFound = "SpellNotFound";
    }

    // DM tárgygenerátor: sablonból teljes másolatot készít (Item), és ráteszi a módosításokat
    public class ItemGeneratorService
    {
        private readonly AppDbContext _db;

        public ItemGeneratorService(AppDbContext db)
        {
            _db = db;
        }

        // ===================== Lekérdezések =====================

        public async Task<List<ItemTemplateDto>> GetTemplatesAsync(string language)
        {
            var templates = await _db.ItemTemplates
                .Include(t => t.Modifiers)
                .Include(t => t.DamageBonuses)
                .Include(t => t.Spells).ThenInclude(sp => sp.Spell)
                .AsSplitQuery()
                .ToListAsync();
            return templates
                .Select(t => ToDto(t, language))
                .OrderBy(t => t.Kind).ThenBy(t => t.Name)
                .ToList();
        }

        public async Task<List<InventoryListDto>> GetInventoriesAsync()
        {
            var inventories = await _db.Inventories.OrderBy(i => i.Type).ThenBy(i => i.Name).ToListAsync();
            var characterOwners = await _db.Characters.Select(c => new { c.InventoryId, c.Name }).ToListAsync();
            var npcOwners = await _db.Npcs.Select(n => new { n.InventoryId, n.Name }).ToListAsync();

            return inventories.Select(inv => new InventoryListDto(
                inv.Id, inv.Name, inv.Type,
                characterOwners.FirstOrDefault(c => c.InventoryId == inv.Id)?.Name
                    ?? npcOwners.FirstOrDefault(n => n.InventoryId == inv.Id)?.Name))
                .ToList();
        }

        public async Task<List<ItemDto>?> GetInventoryItemsAsync(int inventoryId, string language)
        {
            if (!await _db.Inventories.AnyAsync(i => i.Id == inventoryId)) return null;
            var items = await _db.Items
                .Include(i => i.Modifiers)
                .Include(i => i.DamageBonuses)
                .Include(i => i.Spells).ThenInclude(sp => sp.Spell)
                .AsSplitQuery()
                .Where(i => i.InventoryId == inventoryId)
                .ToListAsync();
            return items.Select(i => CharacterStatsService.ToDto(i, language)).OrderBy(i => i.Name).ToList();
        }

        // ===================== Generálás =====================

        // Visszatérési érték: (az új tárgy Id-ja, hibakód). Ha a hibakód nem null, nem jött létre semmi.
        public async Task<(int? Id, string? Error)> GenerateAsync(GenerateItemRequest request)
        {
            if (request.Enchantment is < 0 or > 3) return (null, GeneratorErrors.InvalidEnchantment);
            if (request.Quantity < 1) return (null, GeneratorErrors.InvalidQuantity);

            var template = await _db.ItemTemplates
                .Include(t => t.Modifiers)
                .Include(t => t.DamageBonuses)
                .Include(t => t.Spells)
                .AsSplitQuery()
                .FirstOrDefaultAsync(t => t.Id == request.TemplateId);
            if (template == null) return (null, GeneratorErrors.TemplateNotFound);
            if (!await _db.Inventories.AnyAsync(i => i.Id == request.InventoryId)) return (null, GeneratorErrors.InventoryNotFound);

            var item = CreateFromTemplate(template);
            item.InventoryId = request.InventoryId;
            item.Quantity = request.Quantity;
            item.IsHomeBrew = request.IsHomeBrew || template.IsHomeBrew;
            if (request.ValueInCopper is int value) item.ValueInCopper = Math.Max(0, value);

            // Enchant (+1..+3): fegyver és lőszer: támadás + sebzés; páncél és pajzs: AC
            if (request.Enchantment > 0)
            {
                foreach (var target in EnchantTargets(item))
                    item.Modifiers.Add(new ItemModifier { Target = target, Type = ModifierType.Bonus, Value = request.Enchantment });
            }

            // Plusz bónuszok, amiket a DM adott hozzá
            foreach (var m in request.Modifiers ?? new())
                item.Modifiers.Add(new ItemModifier { Target = m.Target, Type = m.Type, Value = m.Value });

            // Plusz sebzések találatkor (fegyver és lőszer), akár több is (pl. +1d6 fire és +1d4 poison)
            if (item is Weapon or Ammunition)
            {
                foreach (var d in (request.DamageBonuses ?? new()).Where(d => d is { Count: > 0, Sides: > 0, Type: not null }))
                    item.DamageBonuses.Add(new ItemDamageBonus { DiceCount = d.Count, DiceSides = d.Sides, DamageType = d.Type!.Value });
            }

            // Varázslatok a tárgyon (pl. egy bot Fireballja 3 töltettel)
            foreach (var sp in request.Spells ?? new())
            {
                if (!await _db.Spells.AnyAsync(x => x.Id == sp.SpellId)) return (null, GeneratorErrors.SpellNotFound);
                item.Spells.Add(new ItemSpell { SpellId = sp.SpellId, MaxCharges = sp.MaxCharges is > 0 ? sp.MaxCharges : null });
            }

            // Név: amit a DM beírt, különben a sablon neve az enchanttal ("+1 Longsword")
            item.Name = HasText(request.Name)
                ? new LocalizedText { Values = Clean(request.Name!) }
                : WithEnchantPrefix(template.Name, request.Enchantment);

            if (HasText(request.Description))
                item.Description = new LocalizedText { Values = Clean(request.Description!) };

            item.Rarity = request.Rarity ?? AutoRarity(item, request.Enchantment, template.Rarity);

            _db.Items.Add(item);
            await _db.SaveChangesAsync();
            return (item.Id, null);
        }

        public async Task<bool> DeleteItemAsync(int itemId)
        {
            var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == itemId);
            if (item == null) return false;
            _db.Items.Remove(item);
            await _db.SaveChangesAsync();
            return true;
        }

        // ===================== Segédfüggvények =====================

        // Teljes másolat a sablonról (a megfelelő típussal: Weapon, Armor, ...)
        public static Item CreateFromTemplate(ItemTemplate t)
        {
            Item item = t switch
            {
                WeaponTemplate w => new Weapon
                {
                    Category = w.Category, DamageDiceCount = w.DamageDiceCount, DamageDiceSides = w.DamageDiceSides,
                    DamageType = w.DamageType, IsRanged = w.IsRanged, Properties = w.Properties,
                    AmmunitionType = w.AmmunitionType, RangeNormal = w.RangeNormal, RangeLong = w.RangeLong
                },
                ArmorTemplate a => new Armor
                {
                    Category = a.Category, BaseArmorClass = a.BaseArmorClass, MaxDexBonus = a.MaxDexBonus,
                    StrengthRequirement = a.StrengthRequirement, StealthDisadvantage = a.StealthDisadvantage
                },
                AmmunitionTemplate am => new Ammunition { AmmunitionType = am.AmmunitionType },
                ConsumableTemplate c => new Consumable
                {
                    UseCost = c.UseCost, HealDiceCount = c.HealDiceCount, HealDiceSides = c.HealDiceSides, HealBonus = c.HealBonus
                },
                _ => new Item()
            };

            item.Name = t.Name.Clone();
            item.Description = t.Description.Clone();
            item.WearSlot = t.WearSlot;
            item.Weight = t.Weight;
            item.ValueInCopper = t.ValueInCopper;
            item.Rarity = t.Rarity;
            item.Icon = t.Icon;
            item.IsHomeBrew = t.IsHomeBrew;
            foreach (var m in t.Modifiers)
                item.Modifiers.Add(new ItemModifier { Target = m.Target, Type = m.Type, Value = m.Value });
            foreach (var d in t.DamageBonuses)
                item.DamageBonuses.Add(new ItemDamageBonus { DiceCount = d.DiceCount, DiceSides = d.DiceSides, DamageType = d.DamageType });
            foreach (var sp in t.Spells)
                item.Spells.Add(new ItemSpell { SpellId = sp.SpellId, MaxCharges = sp.MaxCharges });

            return item;
        }

        private static IEnumerable<ModifierTarget> EnchantTargets(Item item) => item switch
        {
            Weapon or Ammunition => new[] { ModifierTarget.AttackRoll, ModifierTarget.DamageRoll },
            Armor => new[] { ModifierTarget.ArmorClass },
            _ => Array.Empty<ModifierTarget>()
        };

        // DMG szerinti ritkaság: fegyver / pajzs / lőszer +1 uncommon, +2 rare, +3 very rare;
        // páncél eggyel ritkább (+1 rare, +2 very rare, +3 legendary)
        private static Rarity AutoRarity(Item item, int enchantment, Rarity templateRarity)
        {
            if (enchantment == 0) return templateRarity;
            bool bodyArmor = item is Armor { Category: not ArmorCategory.Shield };
            int level = enchantment + (bodyArmor ? 1 : 0);   // 1 = Uncommon, 2 = Rare, ...
            return (Rarity)Math.Max((int)templateRarity, Math.Min(level, (int)Rarity.Legendary));
        }

        private static LocalizedText WithEnchantPrefix(LocalizedText name, int enchantment)
        {
            if (enchantment == 0) return name.Clone();
            return new LocalizedText { Values = name.Values.ToDictionary(kv => kv.Key, kv => $"+{enchantment} {kv.Value}") };
        }

        private static bool HasText(Dictionary<string, string>? values) =>
            values != null && values.Values.Any(v => !string.IsNullOrWhiteSpace(v));

        // Csak a kitöltött nyelveket tartjuk meg, levágott szóközökkel
        private static Dictionary<string, string> Clean(Dictionary<string, string> values) =>
            values.Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                  .ToDictionary(kv => kv.Key.Trim().ToLowerInvariant(), kv => kv.Value.Trim());

        private static ItemTemplateDto ToDto(ItemTemplate t, string language)
        {
            var weapon = t is WeaponTemplate w
                ? new WeaponInfoDto(w.Category, w.DamageDiceCount, w.DamageDiceSides, w.DamageType, w.IsRanged, w.Properties,
                    w.AmmunitionType, w.RangeNormal, w.RangeLong)
                : null;
            var armor = t is ArmorTemplate a
                ? new ArmorInfoDto(a.Category, a.BaseArmorClass, a.MaxDexBonus, a.StrengthRequirement, a.StealthDisadvantage)
                : null;
            var ammo = t is AmmunitionTemplate am
                ? new AmmunitionInfoDto(am.AmmunitionType)
                : null;
            var heal = t is ConsumableTemplate { HealDiceCount: int hc, HealDiceSides: int hs } c
                ? new DiceDto(hc, hs, c.HealBonus ?? 0, null)
                : null;

            string kind = t switch
            {
                WeaponTemplate => "Weapon", ArmorTemplate => "Armor", AmmunitionTemplate => "Ammunition",
                ConsumableTemplate => "Consumable", _ => "Item"
            };

            return new ItemTemplateDto(
                t.Id, t.Name.Get(language), t.Name.Get("en"), t.Name.Get("hu"), kind, t.Icon, t.WearSlot, t.Rarity,
                t.Weight, t.ValueInCopper, t.IsHomeBrew, t.Description.Get(language),
                weapon, armor, ammo, heal,
                t.Modifiers.Select(m => new ModifierDto(m.Target, m.Type, m.Value)).ToList(),
                CharacterStatsService.DamageBonusDtos(t.DamageBonuses),
                t.Spells.Select(sp => new ItemSpellInfoDto(sp.Id, sp.SpellId, sp.Spell.Name.Get(language), sp.Spell.Level, sp.MaxCharges, 0)).ToList());
        }

        // A varázslat katalógus a generátorhoz
        public async Task<List<SpellListDto>> GetSpellsAsync(string language)
        {
            var spells = await _db.Spells.ToListAsync();
            return spells
                .Select(sp => new SpellListDto(sp.Id, sp.Name.Get(language), sp.Level, sp.School))
                .OrderBy(sp => sp.Level).ThenBy(sp => sp.Name)
                .ToList();
        }
    }
}
