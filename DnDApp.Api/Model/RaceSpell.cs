using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Köztes tábla: melyik fajnak melyik spellje van (pl. Tiefling - Thaumaturgy)
    [PrimaryKey(nameof(RaceId), nameof(SpellId))]
    public class RaceSpell
    {
        public int RaceId { get; set; }
        public Race Race { get; set; } = null!;

        public int SpellId { get; set; }
        public Spell Spell { get; set; } = null!;
    }
}
