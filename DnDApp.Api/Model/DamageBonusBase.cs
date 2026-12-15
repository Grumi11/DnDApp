namespace DnDApp.Api.Model
{
    // Plusz sebzés találatkor (pl. +1d6 fire). Egy tárgyon több is lehet (pl. +1d6 fire és +1d4 poison).
    // Absztrakt, nincs saját táblája: a mezői a leszármazottak tábláiba kerülnek (mint a ModifierBase-nél).
    public abstract class DamageBonusBase
    {
        public int Id { get; set; }
        public int DiceCount { get; set; } = 1;
        public int DiceSides { get; set; } = 6;
        public DamageType DamageType { get; set; }
    }
}
