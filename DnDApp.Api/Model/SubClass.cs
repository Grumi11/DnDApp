using System.ComponentModel.DataAnnotations;

namespace DnDApp.Api.Model
{
    // pl. Fighter → Champion, Battle Master, Eldritch Knight
    public class SubClass
    {
        public int Id { get; set; }

        public int ClassId { get; set; }
        public CharacterClass Class { get; set; } = null!;

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Ha a subclass teszi casterré a classt (Eldritch Knight, Arcane Trickster: Third).
        // null = a class beállítása érvényes.
        public SpellcastingType? SpellcastingType { get; set; }
        public Ability? SpellcastingAbility { get; set; }

        public bool IsHomeBrew { get; set; }
    }
}
