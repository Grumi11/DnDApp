using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // A karakter által választott proficiencyk (pl. skillek a classból / backgroundból, toolok)
    // vagy amit a DM kézzel adott. A classból és fajból automatikusan járókat nem itt tároljuk,
    // azok a ClassProficiency / RaceProficiency táblákból számolódnak.
    [PrimaryKey(nameof(CharacterId), nameof(ProficiencyId))]
    public class CharacterProficiency
    {
        public int CharacterId { get; set; }
        public Character Character { get; set; } = null!;

        public int ProficiencyId { get; set; }
        public Proficiency Proficiency { get; set; } = null!;

        // Dupla proficiency bónusz (Rogue, Bard expertise)
        public bool HasExpertise { get; set; }
    }
}
