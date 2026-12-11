namespace DnDApp.Api.Model
{
    // Különleges képesség, pl. Darkvision, Second Wind (faji vagy class képesség)
    public class Feature
    {
        public int Id { get; set; }

        // Több nyelvű név és leírás (jsonb)
        public LocalizedText Name { get; set; } = new();
        public LocalizedText Description { get; set; } = new();

        // Ha akcióként használható (pl. Second Wind: BonusAction). null = passzív (pl. Darkvision)
        public ActionCost? ActionCost { get; set; }

        // Hányszor használható pihenőnként (pl. Second Wind: 1). null = korlátlan
        public int? UsesPerRest { get; set; }
        public RechargeType? Recharge { get; set; }
    }
}
