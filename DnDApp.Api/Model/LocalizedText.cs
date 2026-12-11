namespace DnDApp.Api.Model
{
    // Több nyelvű szöveg (pl. tárgy neve). Az adatbázisban egyetlen jsonb oszlop:
    //   {"en": "Longsword", "hu": "Hosszú kard"}
    // A konverziót az AppDbContext.ConfigureConventions állítja be minden LocalizedText mezőre.
    public class LocalizedText
    {
        public const string DefaultLanguage = "en";

        // Nyelvkód (pl. "hu", "en") → szöveg
        public Dictionary<string, string> Values { get; set; } = new();

        public LocalizedText()
        {
        }

        public LocalizedText(string en, string? hu = null)
        {
            Values["en"] = en;
            if (hu != null) Values["hu"] = hu;
        }

        // Fallback: a kért nyelv → angol → bármelyik meglévő → üres
        // (pl. a DM csak magyarul írta be a homebrew tárgy nevét)
        public string Get(string language)
        {
            if (Values.TryGetValue(language, out var text) && !string.IsNullOrWhiteSpace(text)) return text;
            if (Values.TryGetValue(DefaultLanguage, out text) && !string.IsNullOrWhiteSpace(text)) return text;
            return Values.Values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v)) ?? string.Empty;
        }

        public LocalizedText Clone() => new() { Values = new Dictionary<string, string>(Values) };
    }
}
