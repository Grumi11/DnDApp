using System.ComponentModel.DataAnnotations.Schema;

namespace DnDApp.Api.Model
{
    // Minta lőszer a generátorhoz (ugyanaz a minta / másolat felállás, mint a fegyvereknél)
    [Table("AmmunitionTemplates")]
    public class AmmunitionTemplate : ItemTemplate
    {
        public AmmunitionType AmmunitionType { get; set; }
        public int? ExtraDamageDiceCount { get; set; }
        public int? ExtraDamageDiceSides { get; set; }
        public DamageType? ExtraDamageType { get; set; }
    }
}
