using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Köztes tábla: melyik fajnak melyik képessége van
    // A kulcs a (RaceId, FeatureId) páros, külön Id nem kell
    [PrimaryKey(nameof(RaceId), nameof(FeatureId))]
    public class RaceFeature
    {
        public int RaceId { get; set; }
        public Race Race { get; set; } = null!;

        public int FeatureId { get; set; }
        public Feature Feature { get; set; } = null!;
    }
}
