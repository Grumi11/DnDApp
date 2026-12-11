using System.Text.Json;
using DnDApp.Api.Model;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DnDApp.Api.Data
{
    // LocalizedText ↔ JSON szöveg átalakítás az adatbázishoz
    public class LocalizedTextConverter : ValueConverter<LocalizedText, string>
    {
        public LocalizedTextConverter()
            : base(
                text => JsonSerializer.Serialize(text.Values, (JsonSerializerOptions?)null),
                json => new LocalizedText
                {
                    Values = JsonSerializer.Deserialize<Dictionary<string, string>>(json, (JsonSerializerOptions?)null) ?? new Dictionary<string, string>()
                })
        {
        }
    }

    // Az EF ezzel veszi észre, ha egy LocalizedText tartalma megváltozott
    // (az objektum ugyanaz marad, csak a szótár tartalma más)
    public class LocalizedTextComparer : ValueComparer<LocalizedText>
    {
        public LocalizedTextComparer()
            : base(
                (a, b) => ToJson(a) == ToJson(b),
                text => ToJson(text).GetHashCode(),
                text => text.Clone())
        {
        }

        private static string ToJson(LocalizedText? text) =>
            text == null ? "" : JsonSerializer.Serialize(text.Values.OrderBy(kv => kv.Key), (JsonSerializerOptions?)null);
    }
}
