using System.ComponentModel.DataAnnotations.Schema;

namespace DnDApp.Api.Model
{
    // Minta páncél (pl. alap Leather, Chain Mail, Shield). Örököl az ItemTemplate-ből.
    [Table("ArmorTemplates")]
    public class ArmorTemplate : ItemTemplate
    {
        public ArmorCategory Category { get; set; }

        // Páncélnál az alap AC (Leather: 11, Chain Mail: 16), pajzsnál a bónusz (Shield: 2)
        public int BaseArmorClass { get; set; }

        // Mennyi DEX modifier adódhat hozzá: null = korlátlan (Light), 2 (Medium), 0 (Heavy)
        public int? MaxDexBonus { get; set; }

        // Heavy páncéloknál: ennyi STR kell, különben -10 láb sebesség
        public int? StrengthRequirement { get; set; }

        public bool StealthDisadvantage { get; set; }
    }
}
