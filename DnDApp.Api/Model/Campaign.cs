using System.ComponentModel.DataAnnotations;

namespace DnDApp.Api.Model
{
    public class Campaign
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        [Range(1, 10)]
        public int MaxPlayerCount { get; set; } = 6;
        public List<CampaignMember> Members { get; set; } = new(); //csak c#, ebből nincs tábla
        public int DungeonMasterId { get; set; }
        public User DungeonMaster { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
