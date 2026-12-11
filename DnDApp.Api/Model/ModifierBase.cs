namespace DnDApp.Api.Model
{
    // Közös ős a tárgy-módosítóknak. Absztrakt, és nincs DbSet-je,
    // ezért nem lesz saját táblája: a mezői a leszármazottak tábláiba kerülnek.
    public abstract class ModifierBase
    {
        public int Id { get; set; }
        public ModifierTarget Target { get; set; }
        public ModifierType Type { get; set; }
        public int Value { get; set; }
    }
}
