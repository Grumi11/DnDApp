namespace DnDApp.Api.Model
{
    // Egy tárgy által adott varázslat (pl. Staff of Fire: Fireball).
    // MaxCharges: hány töltet (hosszú pihenőre visszatöltődik); null = töltet nélkül, a viselő a saját spellslotjából varázsolja
    public abstract class ItemSpellBase
    {
        public int Id { get; set; }

        public int SpellId { get; set; }
        public Spell Spell { get; set; } = null!;

        public int? MaxCharges { get; set; }
    }
}
