using System.ComponentModel.DataAnnotations.Schema;

namespace DnDApp.Api.Model
{
    // Nincs saját táblája: a mezői beolvadnak annak a táblájába, aki tartalmazza
    // (pl. Characters tábla: Abilities_Strength, Abilities_Dexterity, ...)
    [ComplexType]
    public class AbilityScores
    {
        public int Strength { get; set; } = 10;
        public int Dexterity { get; set; } = 10;
        public int Constitution { get; set; } = 10;
        public int Intelligence { get; set; } = 10;
        public int Wisdom { get; set; } = 10;
        public int Charisma { get; set; } = 10;

        // Számolt értékek: csak getterük van, ezért nem lesz belőlük oszlop
        public int StrengthModifier => GetModifier(Strength);
        public int DexterityModifier => GetModifier(Dexterity);
        public int ConstitutionModifier => GetModifier(Constitution);
        public int IntelligenceModifier => GetModifier(Intelligence);
        public int WisdomModifier => GetModifier(Wisdom);
        public int CharismaModifier => GetModifier(Charisma);

        // 10-11 → +0, 14 → +2, 8 → -1
        // Lefelé kerekítés kell: (9 - 10) / 2 sima int osztással 0 lenne, de -1 a helyes
        public static int GetModifier(int score) => (int)Math.Floor((score - 10) / 2.0);
    }
}
