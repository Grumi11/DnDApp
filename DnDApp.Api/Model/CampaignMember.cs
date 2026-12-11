using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    [Index(nameof(UserId), nameof(CampaignId), IsUnique = true)]
    public class CampaignMember
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int CampaignId { get; set; }
        public Campaign Campaign { get; set; } = null!;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
