using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Melyik spellt ismeri / készítette elő a karakter
    [PrimaryKey(nameof(CharacterId), nameof(SpellId))]
    public class CharacterSpell
    {
        public int CharacterId { get; set; }
        public Character Character { get; set; } = null!;

        public int SpellId { get; set; }
        public Spell Spell { get; set; } = null!;

        // Melyik class-ból tudja (ettől függ, melyik ability-vel varázsol). null = pl. fajból
        public int? ClassId { get; set; }
        public CharacterClass? Class { get; set; }

        // Előkészítve (Wizard, Cleric...). A cantripek mindig használhatók.
        public bool IsPrepared { get; set; }

        // Mindig előkészített (pl. domain spellek), nem számít bele a limitbe
        public bool IsAlwaysPrepared { get; set; }
    }
}
