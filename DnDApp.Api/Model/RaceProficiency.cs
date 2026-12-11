using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Fajból jövő proficiency (pl. Mountain Dwarf: Light és Medium armor)
    [PrimaryKey(nameof(RaceId), nameof(ProficiencyId))]
    public class RaceProficiency
    {
        public int RaceId { get; set; }
        public Race Race { get; set; } = null!;

        public int ProficiencyId { get; set; }
        public Proficiency Proficiency { get; set; } = null!;
    }
}
