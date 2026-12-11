namespace DnDApp.Api.Model
{
    // Egy minta tárgy bónusza. Másoláskor ezek is átmásolódnak ItemModifier-ként.
    public class ItemTemplateModifier : ModifierBase
    {
        public int ItemTemplateId { get; set; }
        public ItemTemplate ItemTemplate { get; set; } = null!;
    }
}
