using System.ComponentModel.DataAnnotations.Schema;

namespace DnDApp.Api.Model
{
    // Class katalógus (Fighter, Wizard, ...). "Class" kulcsszó C#-ban, ezért CharacterClass.
    [Table("Classes")]
    public class CharacterClass
    {
        public int Id { get; set; }

        // Több nyelvű név és leírás (jsonb)
        public LocalizedText Name { get; set; } = new();
        public LocalizedText Description { get; set; } = new();

        // Hit die oldalszáma: 6 (Wizard), 8, 10, 12 (Barbarian)
        public int HitDie { get; set; } = 8;

        public SpellcastingType SpellcastingType { get; set; } = SpellcastingType.None;

        // Melyik ability-vel castol (Wizard: INT, Cleric: WIS). null = nem caster.
        public Ability? SpellcastingAbility { get; set; }

        // Hányadik szinten választ subclasst (Cleric: 1, Wizard: 2, a legtöbb: 3)
        public int SubClassLevel { get; set; } = 3;

        public bool IsHomeBrew { get; set; }

        public List<SubClass> SubClasses { get; set; } = new();
        public List<ClassProficiency> Proficiencies { get; set; } = new();
        public List<ClassFeature> Features { get; set; } = new();
        public List<ClassSpell> Spells { get; set; } = new();
    }
}
