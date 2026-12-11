using System.ComponentModel.DataAnnotations;

namespace DnDApp.Api.Model
{
    public class Spell
    {
        public int Id { get; set; }

        // Több nyelvű név és leírás (jsonb)
        public LocalizedText Name { get; set; } = new();

        public SpellSchool School { get; set; }

        // 0 = cantrip
        [Range(0, 9)]
        public int Level { get; set; }

        public LocalizedText Description { get; set; } = new();
        public LocalizedText HigherLevelDescription { get; set; } = new();

        // Mibe kerül a varázslás (action, bonus action, reaction, vagy hosszabb)
        public ActionCost CastingCost { get; set; } = ActionCost.Action;

        public RangeType RangeType { get; set; }
        public int? RangeInFeet { get; set; }

        // Területi hatás sugara lábban (pl. Fireball: 20). null = egy célpont
        public int? AreaRadiusFeet { get; set; }

        public DurationType DurationType { get; set; }
        public int? DurationAmount { get; set; }

        public bool RequiresConcentration { get; set; }
        public bool IsRitual { get; set; }

        // Komponensek
        public bool HasVerbal { get; set; }
        public bool HasSomatic { get; set; }
        public bool HasMaterial { get; set; }
        public LocalizedText MaterialDescription { get; set; } = new();

        // --- Harci adatok (a "támadás / mentő / sebzés" kiszámolásához) ---

        // Varázslat támadó dobás kell hozzá (pl. Fire Bolt)
        public bool IsSpellAttack { get; set; }

        // A célpont mentődobása (pl. Fireball: Dexterity). null = nincs mentő
        public Ability? SaveAbility { get; set; }

        // Sebzés, pl. Fireball: 8d6 fire; Magic Missile: 3d4 + 3 force
        public int? DamageDiceCount { get; set; }
        public int? DamageDiceSides { get; set; }
        public int? DamageBonus { get; set; }
        public DamageType? DamageType { get; set; }

        // Gyógyítás, pl. Cure Wounds: 1d8 (+ varázsló módosító)
        public int? HealDiceCount { get; set; }
        public int? HealDiceSides { get; set; }

        // Magasabb szintű slotból varázsolva szintenként ennyi plusz kocka (Fireball: 1)
        public int? ExtraDicePerSlotLevel { get; set; }

        // Cantrip: a kockák száma nő az 5., 11. és 17. karakterszinten (pl. Fire Bolt 1d10 → 2d10)
        public bool ScalesWithCharacterLevel { get; set; }

        public bool IsHomeBrew { get; set; }
    }
}
