namespace DnDApp.Api.Model
{
    // 5e fegyver tulajdonságok. [Flags]: egy fegyvernek egyszerre több is lehet,
    // pl. Hand Crossbow = Light | Loading | Ammunition. Az adatbázisban egyetlen szám.
    [Flags]
    public enum WeaponProperty
    {
        None = 0,
        Light = 1,        // két kézben forgatható (mellékkézbe is mehet)
        Finesse = 2,      // STR helyett DEX-szel is lehet támadni
        Heavy = 4,        // kis termetűeknek hátrány
        TwoHanded = 8,    // mindkét kéz kell hozzá
        Versatile = 16,   // két kézzel nagyobb sebzés
        Thrown = 32,      // hajítható
        Reach = 64,       // +5 láb elérés
        Loading = 128,    // körönként egy lövés
        Ammunition = 256, // lőszer kell hozzá
        Special = 512     // különleges szabály (pl. Lance, Net)
    }
}
