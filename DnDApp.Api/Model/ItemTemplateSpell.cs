namespace DnDApp.Api.Model
{
    // Egy minta tárgy varázslata (a generátor átmásolja ItemSpell-ként)
    public class ItemTemplateSpell : ItemSpellBase
    {
        public int ItemTemplateId { get; set; }
        public ItemTemplate ItemTemplate { get; set; } = null!;
    }
}
