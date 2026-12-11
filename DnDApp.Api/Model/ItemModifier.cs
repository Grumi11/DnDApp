namespace DnDApp.Api.Model
{
    // Egy konkrét tárgy egyik bónusza (pl. a játékosnál lévő Ring of Protection +1 AC-je)
    public class ItemModifier : ModifierBase
    {
        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;
    }
}
