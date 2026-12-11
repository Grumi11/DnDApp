namespace DnDApp.Api.Model
{
    // Faji bónusz, pl. Mountain Dwarf: +2 Strength, +2 Constitution.
    // Ugyanaz a felépítés, mint a tárgyak bónuszainál (ModifierBase), így a számolás is ugyanúgy megy.
    public class RaceModifier : ModifierBase
    {
        public int RaceId { get; set; }
        public Race Race { get; set; } = null!;
    }
}
