using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Class spell lista: melyik class tanulhatja a spellt (pl. Fireball: Wizard, Sorcerer)
    [PrimaryKey(nameof(ClassId), nameof(SpellId))]
    public class ClassSpell
    {
        public int ClassId { get; set; }
        public CharacterClass Class { get; set; } = null!;

        public int SpellId { get; set; }
        public Spell Spell { get; set; } = null!;
    }
}
