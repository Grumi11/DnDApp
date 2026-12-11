namespace DnDApp.Api.Model
{
    // Milyen lőszert használ egy fegyver, illetve milyen fajta egy lőszer.
    // A sima lőszer végtelen (nem tároljuk), csak a különlegeseket (pl. Arrow of Thunder) tartjuk számon.
    public enum AmmunitionType
    {
        Arrow,          // íjak
        Bolt,           // számszeríjak
        SlingBullet,    // parittya
        BlowgunNeedle   // fúvócső
    }
}
