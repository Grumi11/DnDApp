using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Multiclass: egy karakternek több sora is lehet (pl. Fighter 3 + Wizard 2)
    // A karakter teljes szintje ezek összege.
    [Index(nameof(CharacterId), nameof(ClassId), IsUnique = true)]
    public class CharacterClassLevel
    {
        public int Id { get; set; }

        public int CharacterId { get; set; }
        public Character Character { get; set; } = null!;

        public int ClassId { get; set; }
        public CharacterClass Class { get; set; } = null!;

        // null, amíg el nem éri a SubClassLevel-t
        public int? SubClassId { get; set; }
        public SubClass? SubClass { get; set; }

        public int Level { get; set; } = 1;

        // Az első class, amivel indult: multiclassnál ettől függ, milyen proficiencyket kap
        public bool IsStartingClass { get; set; }
    }
}
