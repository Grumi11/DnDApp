using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DnDApp.Api.Model
{
    // Egy konkrét tárgy, ami valakinél / valahol van (másolat a sablonról)
    [Table("Items")]
    public class Item
    {
        public int Id { get; set; }

        // Melyik inventoryban van (karakter, bolt vagy láda)
        public int InventoryId { get; set; }
        public Inventory Inventory { get; set; } = null!;

        // Több nyelvű név és leírás (jsonb), pl. {"en": "Longsword", "hu": "Hosszú kard"}
        public LocalizedText Name { get; set; } = new();

        // Milyen helyre vehető fel. null = nem vehető fel (pl. potion, kötél)
        public WearSlot? WearSlot { get; set; }

        public LocalizedText Description { get; set; } = new();
        // Darabonkénti súly
        public decimal Weight { get; set; }

        // Hány darab van belőle egy halomban (pl. 5 Arrow of Thunder, 3 Potion of Healing)
        public int Quantity { get; set; } = 1;
        public int ValueInCopper { get; set; }
        public Rarity Rarity { get; set; } = Rarity.Common;

        // Ikon a felületen (pl. "axe", "crossbow", "potion"). null = a típusából találja ki
        [MaxLength(30)]
        public string? Icon { get; set; }

        // Hová van felvéve. null = a táskában van
        public EquipmentSlot? EquippedSlot { get; set; }

        // Számolt érték (csak getter, nem lesz oszlop)
        public bool IsEquipped => EquippedSlot != null;
        public bool IsHomeBrew { get; set; }

        // Bónuszok, amiket a tárgy ad (pl. +1 STR, +1 AC)
        public List<ItemModifier> Modifiers { get; set; } = new();

        // Plusz sebzések találatkor (fegyver, lőszer), pl. +1d6 fire, +1d4 poison
        public List<ItemDamageBonus> DamageBonuses { get; set; } = new();

        // Varázslatok, amiket a tárgy ad (felvett állapotban használhatók), pl. egy bot Fireballja
        public List<ItemSpell> Spells { get; set; } = new();
    }
}
