namespace DnDApp.Api.Model
{
    // Egy konkrét tárgy varázslata. A felhasznált töltetek a tárgyon vannak (ha odaadja valakinek, vele megy).
    public class ItemSpell : ItemSpellBase
    {
        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        public int ChargesUsed { get; set; }
    }
}
