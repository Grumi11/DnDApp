namespace DnDApp.Api.Model
{
    // Multiclassnál ebből számoljuk a közös spellslot szintet
    public enum SpellcastingType
    {
        None,   // Fighter, Barbarian, Rogue, Monk
        Full,   // Wizard, Cleric, Druid, Bard, Sorcerer: teljes szint számít
        Half,   // Paladin, Ranger: szint / 2
        Third,  // Eldritch Knight, Arcane Trickster (subclass): szint / 3
        Pact    // Warlock: külön Pact Magic slotok, nem adódik össze a többivel
    }
}
