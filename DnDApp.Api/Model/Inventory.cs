using System.ComponentModel.DataAnnotations;

namespace DnDApp.Api.Model
{
    // Bármi, amiben tárgyak lehetnek: karakter táskája, bolt készlete, láda
    // Vásárlás / eladás / fosztogatás = egy Item átkerül egyik inventoryból a másikba
    public class Inventory
    {
        public int Id { get; set; }

        public int CampaignId { get; set; }
        public Campaign Campaign { get; set; } = null!;

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public InventoryType Type { get; set; }

        public List<Item> Items { get; set; } = new();
    }
}
