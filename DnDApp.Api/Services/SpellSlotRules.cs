using DnDApp.Api.Model;

namespace DnDApp.Api.Services
{
    // 2014 PHB spellslot táblák (single class és multiclass is)
    public static class SpellSlotRules
    {
        // Spellcaster szint (1–20) → slotok száma szintenként (1.–9. szint). PHB "Multiclass Spellcaster" tábla,
        // ami a full casterek (Wizard, Cleric...) saját táblájával is megegyezik.
        private static readonly int[][] SlotTable =
        {
            new[] { 2, 0, 0, 0, 0, 0, 0, 0, 0 },  // 1
            new[] { 3, 0, 0, 0, 0, 0, 0, 0, 0 },  // 2
            new[] { 4, 2, 0, 0, 0, 0, 0, 0, 0 },  // 3
            new[] { 4, 3, 0, 0, 0, 0, 0, 0, 0 },  // 4
            new[] { 4, 3, 2, 0, 0, 0, 0, 0, 0 },  // 5
            new[] { 4, 3, 3, 0, 0, 0, 0, 0, 0 },  // 6
            new[] { 4, 3, 3, 1, 0, 0, 0, 0, 0 },  // 7
            new[] { 4, 3, 3, 2, 0, 0, 0, 0, 0 },  // 8
            new[] { 4, 3, 3, 3, 1, 0, 0, 0, 0 },  // 9
            new[] { 4, 3, 3, 3, 2, 0, 0, 0, 0 },  // 10
            new[] { 4, 3, 3, 3, 2, 1, 0, 0, 0 },  // 11
            new[] { 4, 3, 3, 3, 2, 1, 0, 0, 0 },  // 12
            new[] { 4, 3, 3, 3, 2, 1, 1, 0, 0 },  // 13
            new[] { 4, 3, 3, 3, 2, 1, 1, 0, 0 },  // 14
            new[] { 4, 3, 3, 3, 2, 1, 1, 1, 0 },  // 15
            new[] { 4, 3, 3, 3, 2, 1, 1, 1, 0 },  // 16
            new[] { 4, 3, 3, 3, 2, 1, 1, 1, 1 },  // 17
            new[] { 4, 3, 3, 3, 3, 1, 1, 1, 1 },  // 18
            new[] { 4, 3, 3, 3, 3, 2, 1, 1, 1 },  // 19
            new[] { 4, 3, 3, 3, 3, 2, 2, 1, 1 },  // 20
        };

        // Warlock Pact Magic: warlock szint → (slotok száma, slot szintje)
        private static readonly (int Count, int Level)[] PactTable =
        {
            (1, 1), (2, 1), (2, 2), (2, 2), (2, 3), (2, 3), (2, 4), (2, 4), (2, 5), (2, 5),
            (3, 5), (3, 5), (3, 5), (3, 5), (3, 5), (3, 5), (4, 5), (4, 5), (4, 5), (4, 5)
        };

        // A classok spellcasting típusa (a subclass felülírhatja, pl. Eldritch Knight)
        private static SpellcastingType TypeOf(CharacterClassLevel cl) =>
            cl.SubClass?.SpellcastingType ?? cl.Class.SpellcastingType;

        // Slotok szintenként (index 0 = 1. szintű slot). Pact Magic nélkül.
        public static int[] SpellSlots(IEnumerable<CharacterClassLevel> classes)
        {
            var casters = classes
                .Select(cl => (Type: TypeOf(cl), cl.Level))
                .Where(c => c.Type is SpellcastingType.Full or SpellcastingType.Half or SpellcastingType.Third)
                .ToList();

            int casterLevel;
            if (casters.Count == 1)
            {
                // Egy varázsló class: a saját táblája szerint (a Half/Third felfelé kerekít, de csak 2./3. szinttől)
                var (type, level) = casters[0];
                casterLevel = type switch
                {
                    SpellcastingType.Full => level,
                    SpellcastingType.Half => level >= 2 ? (level + 1) / 2 : 0,
                    SpellcastingType.Third => level >= 3 ? (level + 2) / 3 : 0,
                    _ => 0
                };
            }
            else
            {
                // Multiclass: a szintek összeadódnak (Half: fele, Third: harmada, lefelé kerekítve)
                casterLevel = casters.Sum(c => c.Type switch
                {
                    SpellcastingType.Full => c.Level,
                    SpellcastingType.Half => c.Level / 2,
                    SpellcastingType.Third => c.Level / 3,
                    _ => 0
                });
            }

            if (casterLevel <= 0) return new int[9];
            return (int[])SlotTable[Math.Min(casterLevel, 20) - 1].Clone();
        }

        // Warlock Pact Magic slotok (külön, rövid pihenőre töltődnek). null = nincs warlock szint
        public static (int Count, int Level)? PactSlots(IEnumerable<CharacterClassLevel> classes)
        {
            int warlockLevel = classes.Where(cl => TypeOf(cl) == SpellcastingType.Pact).Sum(cl => cl.Level);
            if (warlockLevel <= 0) return null;
            return PactTable[Math.Min(warlockLevel, 20) - 1];
        }
    }
}
