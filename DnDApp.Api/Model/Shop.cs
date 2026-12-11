using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Ha egy NPC-hez tartozik Shop sor, akkor ő boltos.
    // Az árukészlet az NPC inventoryja.
    [Index(nameof(NpcId), IsUnique = true)]
    public class Shop
    {
        public int Id { get; set; }

        public int NpcId { get; set; }
        public Npc Npc { get; set; } = null!;

        // 1.0 = alapár, 1.2 = 20%-kal drágább
        public decimal PriceMultiplier { get; set; } = 1.0m;
    }
}
