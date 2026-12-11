using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Minden nem-játékos szereplő: boltos, őr, goblin, sárkány
    // Hogy boltos-e, azt a hozzá tartozó Shop sor dönti el
    [Index(nameof(InventoryId), IsUnique = true)]
    public class Npc
    {
        public int Id { get; set; }

        public int CampaignId { get; set; }
        public Campaign Campaign { get; set; } = null!;

        // Melyik stat blockból készült
        public int TemplateId { get; set; }
        public CreatureTemplate Template { get; set; } = null!;

        // pl. "Goblin #3" vagy "Bob a kovács"
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public int CurrentHitPoints { get; set; }
        public bool IsAlive { get; set; } = true;

        // Minden NPC-nek van inventoryja: felszerelés vagy ami lootolható róla (pl. Wolf Pelt)
        public int InventoryId { get; set; }
        public Inventory Inventory { get; set; } = null!;

        // null, ha nem boltos
        public Shop? Shop { get; set; }
    }
}
