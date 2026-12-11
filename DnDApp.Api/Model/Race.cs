namespace DnDApp.Api.Model
{
    public class Race
    {
        public int Id { get; set; }

        // Több nyelvű név (jsonb)
        public LocalizedText Name { get; set; } = new();

        // Sétálási sebesség lábban
        public int Speed { get; set; } = 30;

        // Faji bónuszok (pl. +2 STR)
        public List<RaceModifier> Modifiers { get; set; } = new();

        public List<RaceFeature> Features { get; set; } = new();
        public List<RaceSpell> Spells { get; set; } = new();
        public List<RaceProficiency> Proficiencies { get; set; } = new();
    }
}
