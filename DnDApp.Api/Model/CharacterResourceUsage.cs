using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Mennyit használt el a karakter egy erőforrásból (a maximumot számoljuk, ezt tároljuk).
    // Key példák: "slot:1" (1. szintű spellslot), "pact" (Warlock), "feature:12" (pl. Second Wind)
    [PrimaryKey(nameof(CharacterId), nameof(Key))]
    public class CharacterResourceUsage
    {
        public int CharacterId { get; set; }
        public Character Character { get; set; } = null!;

        [MaxLength(40)]
        public string Key { get; set; } = string.Empty;

        public int Used { get; set; }
    }
}
