namespace DnDApp.Api.Model
{
    // Egy minta tárgy plusz sebzése. Másoláskor ezek is átmásolódnak.
    public class ItemTemplateDamageBonus : DamageBonusBase
    {
        public int ItemTemplateId { get; set; }
        public ItemTemplate ItemTemplate { get; set; } = null!;
    }
}
