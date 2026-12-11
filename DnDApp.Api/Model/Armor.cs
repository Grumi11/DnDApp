using System.ComponentModel.DataAnnotations.Schema;

namespace DnDApp.Api.Model
{
    // Konkrét páncél egy inventoryban. Örököl az Item-ből.
    // Az enchant (pl. +1) ItemModifier-ként kerül rá (Target = ArmorClass).
    [Table("Armors")]
    public class Armor : Item
    {
        public ArmorCategory Category { get; set; }
        public int BaseArmorClass { get; set; }
        public int? MaxDexBonus { get; set; }
        public int? StrengthRequirement { get; set; }
        public bool StealthDisadvantage { get; set; }
    }
}
