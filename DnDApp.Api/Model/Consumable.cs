using System.ComponentModel.DataAnnotations.Schema;

namespace DnDApp.Api.Model
{
    // Elhasználható tárgy (pl. Potion of Healing). Használatkor a Quantity csökken.
    [Table("Consumables")]
    public class Consumable : Item
    {
        // Mibe kerül a használata (2014 5e: potion megivása = Action)
        public ActionCost UseCost { get; set; } = ActionCost.Action;

        // Gyógyítás, pl. 2d4 + 2. null = nem gyógyít
        public int? HealDiceCount { get; set; }
        public int? HealDiceSides { get; set; }
        public int? HealBonus { get; set; }
    }
}
