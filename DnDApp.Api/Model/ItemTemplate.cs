using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DnDApp.Api.Model
{
    // Minta tárgy (pl. alap Dagger). Játékos sosem kapja meg közvetlenül,
    // mindig egy másolat (Item) készül belőle.
    [Table("ItemTemplates")]
    public class ItemTemplate
    {
        public int Id { get; set; }

        // Több nyelvű név és leírás (jsonb), pl. {"en": "Longsword", "hu": "Hosszú kard"}
        public LocalizedText Name { get; set; } = new();

        // null = nem felvehető tárgy (pl. potion, kötél)
        public WearSlot? WearSlot { get; set; }

        public LocalizedText Description { get; set; } = new();
        public decimal Weight { get; set; }
        public int ValueInCopper { get; set; }
        public Rarity Rarity { get; set; } = Rarity.Common;

        // Ikon a felületen (pl. "axe", "crossbow", "potion"). null = a típusából találja ki
        [MaxLength(30)]
        public string? Icon { get; set; }
        public bool IsHomeBrew { get; set; }

        // Bónuszok, amiket a tárgy ad (pl. +1 STR, +1 AC)
        public List<ItemTemplateModifier> Modifiers { get; set; } = new();

        public List<ItemTemplateDamageBonus> DamageBonuses { get; set; } = new();
        public List<ItemTemplateSpell> Spells { get; set; } = new();
    }
}
