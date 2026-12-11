using System.ComponentModel.DataAnnotations.Schema;

namespace DnDApp.Api.Model
{
    // Különleges lőszer (pl. Arrow of Thunder, +1 Bolt). A sima lőszer végtelen, abból nincs tárgy.
    // Nem vehető fel (WearSlot = null); harcban, támadáskor lehet kiválasztani, és a Quantity csökken.
    [Table("Ammunition")]
    public class Ammunition : Item
    {
        public AmmunitionType AmmunitionType { get; set; }

        // Plusz sebzés találatkor, pl. 1d4 Thunder. null = nincs (pl. egy sima +1-es nyílvessző)
        public int? ExtraDamageDiceCount { get; set; }
        public int? ExtraDamageDiceSides { get; set; }
        public DamageType? ExtraDamageType { get; set; }
    }
}
