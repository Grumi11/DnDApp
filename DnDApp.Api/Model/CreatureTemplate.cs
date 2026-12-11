using System.ComponentModel.DataAnnotations;

namespace DnDApp.Api.Model
{
    // Stat block: a szörnygenerátor ezt készíti (pl. "Goblin", "Guard", "Commoner")
    public class CreatureTemplate
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // decimal, mert lehet tört is: 1/8 = 0.125, 1/4 = 0.25
        public decimal ChallengeRating { get; set; }

        // Természetes páncél (pl. Owlbear: 13). null = nincs, ilyenkor 10 + DEX az alap.
        // A végső AC a felvett páncélokkal / pajzzsal együtt számolódik, nincs tárolva.
        public int? NaturalArmorClass { get; set; }
        public int MaxHitPoints { get; set; } = 1;
        public int Speed { get; set; } = 30;

        public AbilityScores Abilities { get; set; } = new();

        // Egyelőre szövegként (pl. "Multiattack. ... Bite. ..."), később lehet külön tábla
        public string Actions { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public bool IsHomeBrew { get; set; }
    }
}
