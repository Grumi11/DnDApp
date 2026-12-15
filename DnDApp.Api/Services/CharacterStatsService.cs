using DnDApp.Api.Dtos;
using DnDApp.Api.Model;

namespace DnDApp.Api.Services
{
    // Kiszámolja a karakter végső értékeit (alap + faj + felvett tárgyak + jártasságok),
    // és mindegyikhez a levezetést is. Semmit nem ment el, mindig az aktuális állapotból számol.
    //
    // A karaktert a CharacterQueries.WithEverything() betöltésével kell átadni!
    public class CharacterStatsService
    {
        // Egy bónusz a forrásával együtt (faj vagy tárgy)
        private record Contribution(ModifierTarget Target, ModifierType Type, int Value, StatSourceKind Kind, string Name);

        // Egy jártasság a forrásával együtt
        private record ProficiencyEntry(Proficiency Proficiency, StatSourceKind Kind, string? SourceName, bool Expertise);

        // ===================== Inventory oldal =====================

        public CharacterSheetDto BuildSheet(Character character, string language)
        {
            var calc = Calculate(character, Array.Empty<Proficiency>(), language);

            return new CharacterSheetDto(
                character.Id,
                character.Name,
                character.Race.Name.Get(language),
                Classes(character, language),
                character.TotalLevel,
                character.ProficiencyBonus,
                calc.Combat["ArmorClass"].Value,
                calc.Combat["Speed"].Value,
                calc.Combat["MaxHitPoints"].Value,
                character.CurrentHitPoints,
                character.Copper,
                calc.Abilities.First(a => a.Ability == Ability.Strength).Score * 15m,
                calc.Abilities.Select(a => new AbilityDto(a.Ability, a.Base, a.Score, a.Modifier)).ToList(),
                character.Inventory.Items.Select(i => ToDto(i, language)).OrderBy(i => i.Name).ToList());
        }

        // ===================== Statok oldal =====================

        // skillAndSaveCatalog: az összes Skill és SavingThrow típusú Proficiency (hogy a nem jártasakat is listázzuk)
        public CharacterStatsDto BuildStats(Character character, IReadOnlyList<Proficiency> skillAndSaveCatalog, string language)
        {
            var calc = Calculate(character, skillAndSaveCatalog, language);

            string[] combatOrder = { "ArmorClass", "Initiative", "Speed", "MaxHitPoints", "ProficiencyBonus", "PassivePerception" };

            return new CharacterStatsDto(
                character.Id,
                character.Name,
                character.Race.Name.Get(language),
                Classes(character, language),
                character.TotalLevel,
                character.CurrentHitPoints,
                calc.Abilities,
                combatOrder.Select(k => calc.Combat[k]).ToList(),
                calc.SavingThrows,
                calc.Skills,
                calc.Proficiencies,
                calc.Features);
        }

        // ===================== Számolás =====================

        private record Calculation(
            List<AbilityStatDto> Abilities,
            Dictionary<string, ValueStatDto> Combat,
            List<SavingThrowDto> SavingThrows,
            List<SkillDto> Skills,
            List<ProficiencyDto> Proficiencies,
            List<FeatureDto> Features);

        private static Calculation Calculate(Character character, IReadOnlyList<Proficiency> catalog, string language)
        {
            string raceName = character.Race.Name.Get(language);
            var equipped = character.Inventory.Items.Where(i => i.IsEquipped).ToList();

            // Minden bónusz egy listában: faj + felvett tárgyak
            var contributions = character.Race.Modifiers
                .Select(m => new Contribution(m.Target, m.Type, m.Value, StatSourceKind.Race, raceName))
                .Concat(equipped.SelectMany(item => item.Modifiers.Select(m =>
                    new Contribution(m.Target, m.Type, m.Value, StatSourceKind.Item, item.Name.Get(language)))))
                .ToList();

            // --- Ability score-ok ---
            var abilities = new List<AbilityStatDto>
            {
                CalculateAbility(Ability.Strength, character.Abilities.Strength, contributions),
                CalculateAbility(Ability.Dexterity, character.Abilities.Dexterity, contributions),
                CalculateAbility(Ability.Constitution, character.Abilities.Constitution, contributions),
                CalculateAbility(Ability.Intelligence, character.Abilities.Intelligence, contributions),
                CalculateAbility(Ability.Wisdom, character.Abilities.Wisdom, contributions),
                CalculateAbility(Ability.Charisma, character.Abilities.Charisma, contributions)
            };
            int Mod(Ability a) => abilities.First(x => x.Ability == a).Modifier;
            int strength = abilities.First(x => x.Ability == Ability.Strength).Score;

            int proficiencyBonus = character.ProficiencyBonus;
            var proficiencies = CollectProficiencies(character, language);

            // --- Harci értékek ---
            var armors = equipped.OfType<Armor>().ToList();
            var bodyArmor = armors.FirstOrDefault(a => a.Category != ArmorCategory.Shield);

            var combat = new Dictionary<string, ValueStatDto>
            {
                ["ArmorClass"] = ArmorClass(bodyArmor, armors, Mod(Ability.Dexterity), contributions, language),
                ["Initiative"] = Sum("Initiative",
                    new List<StatSourceDto> { AbilitySource(Ability.Dexterity, Mod(Ability.Dexterity)) }
                        .Concat(BonusSources(contributions, ModifierTarget.Initiative))),
                ["Speed"] = Speed(character.Race.Speed, raceName, bodyArmor, strength, contributions, language),
                ["MaxHitPoints"] = Sum("MaxHitPoints",
                    new List<StatSourceDto> { new(StatSourceKind.Base, null, ModifierType.Bonus, character.MaxHitPoints) }
                        .Concat(BonusSources(contributions, ModifierTarget.MaxHitPoints))),
                ["ProficiencyBonus"] = new ValueStatDto("ProficiencyBonus", proficiencyBonus,
                    new List<StatSourceDto> { new(StatSourceKind.Level, null, ModifierType.Bonus, proficiencyBonus) })
            };

            // --- Mentődobások ---
            var savingThrows = Enum.GetValues<Ability>().Select(ability =>
            {
                var sources = new List<StatSourceDto> { AbilitySource(ability, Mod(ability)) };
                var prof = proficiencies.FirstOrDefault(p =>
                    p.Proficiency.Type == ProficiencyType.SavingThrow && p.Proficiency.Ability == ability);
                if (prof != null)
                    sources.Add(new(StatSourceKind.Proficiency, prof.SourceName, ModifierType.Bonus, proficiencyBonus));
                sources.AddRange(BonusSources(contributions, ModifierTarget.SavingThrows));
                return new SavingThrowDto(ability, sources.Sum(s => s.Value), prof != null, sources);
            }).ToList();

            // --- Skillek ---
            var skills = catalog
                .Where(p => p.Type == ProficiencyType.Skill && p.Ability != null)
                .OrderBy(p => p.Name)
                .Select(skill =>
                {
                    var ability = skill.Ability!.Value;
                    var sources = new List<StatSourceDto> { AbilitySource(ability, Mod(ability)) };
                    var entries = proficiencies.Where(p => p.Proficiency.Id == skill.Id).ToList();
                    bool proficient = entries.Count > 0;
                    bool expertise = entries.Any(e => e.Expertise);
                    if (proficient)
                        sources.Add(new(StatSourceKind.Proficiency, entries[0].SourceName, ModifierType.Bonus, proficiencyBonus));
                    if (expertise)
                        sources.Add(new(StatSourceKind.Expertise, null, ModifierType.Bonus, proficiencyBonus));
                    return new SkillDto(skill.Name, ability, sources.Sum(s => s.Value), proficient, expertise, sources);
                })
                .ToList();

            // Passzív észlelés: 10 + Perception skill
            var perception = skills.FirstOrDefault(s => s.Name == "Perception");
            var passiveSources = new List<StatSourceDto> { new(StatSourceKind.Base, null, ModifierType.Bonus, 10) };
            passiveSources.AddRange(perception?.Sources ?? new List<StatSourceDto> { AbilitySource(Ability.Wisdom, Mod(Ability.Wisdom)) });
            combat["PassivePerception"] = Sum("PassivePerception", passiveSources);

            // --- Jártasságok (páncél, fegyver, eszköz); a skillek és mentők fent külön vannak ---
            var proficiencyList = proficiencies
                .Where(p => p.Proficiency.Type is ProficiencyType.Armor or ProficiencyType.Weapon or ProficiencyType.Tool)
                .GroupBy(p => p.Proficiency.Id)
                .Select(g =>
                {
                    var p = g.First().Proficiency;
                    return new ProficiencyDto(p.Type, p.Name, p.ArmorCategory, p.WeaponCategory,
                        g.Select(e => new SourceRefDto(e.Kind, e.SourceName)).ToList());
                })
                .OrderBy(p => p.Type).ThenBy(p => p.ArmorCategory).ThenBy(p => p.WeaponCategory).ThenBy(p => p.Name)
                .ToList();

            // --- Képességek: faji + class (amit a szintje alapján már megkapott) ---
            var features = character.Race.Features
                .Select(rf => new FeatureDto(rf.Feature.Name.Get(language), rf.Feature.Description.Get(language),
                    new SourceRefDto(StatSourceKind.Race, raceName), null))
                .Concat(character.Classes.SelectMany(cl => cl.Class.Features
                    .Where(cf => cf.Level <= cl.Level && (cf.SubClassId == null || cf.SubClassId == cl.SubClassId))
                    .OrderBy(cf => cf.Level)
                    .Select(cf => new FeatureDto(cf.Feature.Name.Get(language), cf.Feature.Description.Get(language),
                        new SourceRefDto(StatSourceKind.Class, cl.Class.Name.Get(language)), cf.Level))))
                .ToList();

            return new Calculation(abilities, combat, savingThrows, skills, proficiencyList, features);
        }

        private static AbilityStatDto CalculateAbility(Ability ability, int baseScore, List<Contribution> contributions)
        {
            var target = Enum.Parse<ModifierTarget>(ability.ToString());
            var sources = new List<StatSourceDto> { new(StatSourceKind.Base, null, ModifierType.Bonus, baseScore) };

            int score = baseScore;
            foreach (var c in contributions.Where(c => c.Target == target && c.Type == ModifierType.Bonus))
            {
                score += c.Value;
                sources.Add(new(c.Kind, c.Name, c.Type, c.Value));
            }

            // SetTo: pl. Gauntlets of Ogre Power → 19, de csak ha az érték alacsonyabb volt
            foreach (var c in contributions.Where(c => c.Target == target && c.Type == ModifierType.SetTo))
            {
                bool applied = c.Value > score;
                if (applied) score = c.Value;
                sources.Add(new(c.Kind, c.Name, c.Type, c.Value, applied));
            }

            return new AbilityStatDto(ability, baseScore, score, AbilityScores.GetModifier(score), sources);
        }

        private static ValueStatDto ArmorClass(Armor? bodyArmor, List<Armor> armors, int dexModifier,
            List<Contribution> contributions, string language)
        {
            var sources = new List<StatSourceDto>();

            if (bodyArmor == null)
            {
                // Páncél nélkül: 10 + DEX
                sources.Add(new(StatSourceKind.Base, null, ModifierType.Bonus, 10));
                sources.Add(AbilitySource(Ability.Dexterity, dexModifier));
            }
            else
            {
                // Páncélban: a páncél alapja + DEX (a páncéltól függően korlátozva)
                sources.Add(new(StatSourceKind.Armor, bodyArmor.Name.Get(language), ModifierType.Bonus, bodyArmor.BaseArmorClass));
                int dex = bodyArmor.MaxDexBonus is int max ? Math.Min(dexModifier, max) : dexModifier;
                if (bodyArmor.MaxDexBonus != 0)
                    sources.Add(AbilitySource(Ability.Dexterity, dex));
            }

            foreach (var shield in armors.Where(a => a.Category == ArmorCategory.Shield))
                sources.Add(new(StatSourceKind.Shield, shield.Name.Get(language), ModifierType.Bonus, shield.BaseArmorClass));

            sources.AddRange(BonusSources(contributions, ModifierTarget.ArmorClass));
            return Sum("ArmorClass", sources);
        }

        private static ValueStatDto Speed(int raceSpeed, string raceName, Armor? bodyArmor, int strength,
            List<Contribution> contributions, string language)
        {
            var sources = new List<StatSourceDto> { new(StatSourceKind.Race, raceName, ModifierType.Bonus, raceSpeed) };
            sources.AddRange(BonusSources(contributions, ModifierTarget.Speed));

            // Nehéz páncél, amihez nincs elég Strength: -10 láb
            if (bodyArmor?.StrengthRequirement is int required && strength < required)
                sources.Add(new(StatSourceKind.HeavyArmorPenalty, bodyArmor.Name.Get(language), ModifierType.Bonus, -10));

            return Sum("Speed", sources);
        }

        // Jártas-e a karakter ezzel a fegyverrel (kategória, pl. "Martial weapons", vagy konkrét fegyver, pl. "Battleaxe")
        public static bool IsProficientWithWeapon(Character character, Weapon weapon)
        {
            string englishName = weapon.Name.Get("en");
            return CollectProficiencies(character, "en").Any(p =>
                p.Proficiency.Type == ProficiencyType.Weapon &&
                (p.Proficiency.WeaponCategory == weapon.Category
                 || string.Equals(p.Proficiency.Name, englishName, StringComparison.OrdinalIgnoreCase)));
        }

        // Jártasságok összegyűjtése: classokból, fajból és a karakter saját választásaiból
        private static List<ProficiencyEntry> CollectProficiencies(Character character, string language)
        {
            var result = new List<ProficiencyEntry>();

            foreach (var cl in character.Classes)
            {
                // Multiclassnál a nem kezdő class csak a GrantedOnMulticlass jártasságokat adja
                foreach (var cp in cl.Class.Proficiencies.Where(cp => cl.IsStartingClass || cp.GrantedOnMulticlass))
                    result.Add(new(cp.Proficiency, StatSourceKind.Class, cl.Class.Name.Get(language), false));
            }

            foreach (var rp in character.Race.Proficiencies)
                result.Add(new(rp.Proficiency, StatSourceKind.Race, character.Race.Name.Get(language), false));

            foreach (var chosen in character.Proficiencies)
                result.Add(new(chosen.Proficiency, StatSourceKind.Chosen, null, chosen.HasExpertise));

            return result;
        }

        private static List<ClassLevelDto> Classes(Character character, string language) =>
            character.Classes.Select(c => new ClassLevelDto(c.Class.Name.Get(language), c.Level)).ToList();

        private static StatSourceDto AbilitySource(Ability ability, int modifier) =>
            new(StatSourceKind.AbilityModifier, ability.ToString(), ModifierType.Bonus, modifier);

        private static IEnumerable<StatSourceDto> BonusSources(List<Contribution> contributions, ModifierTarget target) =>
            contributions.Where(c => c.Target == target && c.Type == ModifierType.Bonus)
                .Select(c => new StatSourceDto(c.Kind, c.Name, c.Type, c.Value));

        private static ValueStatDto Sum(string key, IEnumerable<StatSourceDto> sources)
        {
            var list = sources.ToList();
            return new ValueStatDto(key, list.Where(s => s.Applied).Sum(s => s.Value), list);
        }

        public static ItemDto ToDto(Item item, string language)
        {
            var weapon = item is Weapon w
                ? new WeaponInfoDto(w.Category, w.DamageDiceCount, w.DamageDiceSides, w.DamageType, w.IsRanged, w.Properties, w.AmmunitionType,
                    w.RangeNormal, w.RangeLong)
                : null;

            var armor = item is Armor a
                ? new ArmorInfoDto(a.Category, a.BaseArmorClass, a.MaxDexBonus, a.StrengthRequirement, a.StealthDisadvantage)
                : null;

            var ammunition = item is Ammunition am
                ? new AmmunitionInfoDto(am.AmmunitionType)
                : null;

            string kind = item switch { Weapon => "Weapon", Armor => "Armor", Ammunition => "Ammunition", _ => "Item" };

            return new ItemDto(
                item.Id, item.Name.Get(language), kind, item.Icon, item.WearSlot, item.EquippedSlot, EquipmentRules.AllowedSlots(item), item.Rarity,
                item.Description.Get(language), item.Weight, item.Quantity, item.ValueInCopper, item.IsHomeBrew,
                weapon, armor, ammunition,
                item.Modifiers.Select(m => new ModifierDto(m.Target, m.Type, m.Value)).ToList(),
                DamageBonusDtos(item.DamageBonuses),
                item.Spells.Select(sp => new ItemSpellInfoDto(sp.Id, sp.SpellId, sp.Spell.Name.Get(language), sp.Spell.Level,
                    sp.MaxCharges, sp.ChargesUsed)).ToList());
        }

        public static List<DiceDto> DamageBonusDtos(IEnumerable<DamageBonusBase> bonuses) =>
            bonuses.Select(b => new DiceDto(b.DiceCount, b.DiceSides, 0, b.DamageType)).ToList();
    }
}
