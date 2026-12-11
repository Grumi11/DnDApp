using System.ComponentModel.DataAnnotations.Schema;

namespace DnDApp.Api.Model
{
    // Minta elhasználható tárgy a generátorhoz
    [Table("ConsumableTemplates")]
    public class ConsumableTemplate : ItemTemplate
    {
        public ActionCost UseCost { get; set; } = ActionCost.Action;
        public int? HealDiceCount { get; set; }
        public int? HealDiceSides { get; set; }
        public int? HealBonus { get; set; }
    }
}
