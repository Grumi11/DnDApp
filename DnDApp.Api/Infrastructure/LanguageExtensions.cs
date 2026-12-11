namespace DnDApp.Api.Infrastructure
{
    public static class LanguageExtensions
    {
        public static readonly string[] SupportedLanguages = { "en", "hu" };

        // A kért nyelv a böngésző / app "Accept-Language" fejlécéből, pl. "hu" vagy "hu-HU,hu;q=0.9,en;q=0.8".
        // Az első támogatott nyelvet adja vissza, különben angolt.
        public static string GetLanguage(this HttpRequest request)
        {
            var header = request.Headers.AcceptLanguage.ToString();

            foreach (var part in header.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                var code = part.Split(';')[0].Trim();
                if (code.Length >= 2) code = code[..2].ToLowerInvariant();
                if (SupportedLanguages.Contains(code)) return code;
            }
            return "en";
        }
    }
}
