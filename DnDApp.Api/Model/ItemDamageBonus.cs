namespace DnDApp.Api.Model
{
    // Egy konkrét tárgy plusz sebzése (fegyver vagy lőszer)
    public class ItemDamageBonus : DamageBonusBase
    {
        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;
    }
}
