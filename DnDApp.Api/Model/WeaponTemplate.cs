using System.ComponentModel.DataAnnotations.Schema;

namespace DnDApp.Api.Model
{
    // Minta fegyver. Örököl az ItemTemplate-ből (név, súly, ár stb. onnan jön).
    // Saját táblába kerül, az Id-ja megegyezik az ItemTemplates sor Id-jával.
    [Table("WeaponTemplates")]
    public class WeaponTemplate : ItemTemplate
    {
        public WeaponCategory Category { get; set; }

        // pl. 1d8 -> DiceCount = 1, DiceSides = 8
        public int DamageDiceCount { get; set; } = 1;
        public int DamageDiceSides { get; set; } = 4;
        public DamageType DamageType { get; set; }

        // Távolsági fegyver (íj, számszeríj) → a távolsági szettbe kerül
        public bool IsRanged { get; set; }

        public WeaponProperty Properties { get; set; } = WeaponProperty.None;

        // Milyen lőszert használ (íj: Arrow, számszeríj: Bolt). null = nem kell lőszer.
        // A sima lőszer végtelen; a különlegeseket (Ammunition) támadáskor lehet választani.
        public AmmunitionType? AmmunitionType { get; set; }

        // Hatótáv lábban távolsági / hajítható fegyvernél (pl. Shortbow: 80/320, Dagger: 20/60).
        // null = közelharci (5 láb, Reach-csel 10)
        public int? RangeNormal { get; set; }
        public int? RangeLong { get; set; }

        // Rövidítések a kódhoz (csak getter, nem lesz oszlop)
        public bool IsLight => Properties.HasFlag(WeaponProperty.Light);
        public bool IsTwoHanded => Properties.HasFlag(WeaponProperty.TwoHanded);
    }
}
