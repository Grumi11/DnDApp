namespace DnDApp.Api.Model
{
    // Honnan jön egy érték a levezetésben (a statok oldalon koppintásra ez látszik).
    // A felület fordítja le (magyar / angol); a konkrét név (pl. a tárgy neve) mellette jön.
    public enum StatSourceKind
    {
        Base,               // alap érték (pl. dobott / point buy ability score, 10 az AC-nél)
        Race,               // faj
        Class,              // class
        Item,               // felvett tárgy
        Chosen,             // a játékos választotta (pl. skill) vagy a DM adta
        AbilityModifier,    // ability modifier (pl. DEX módosító)
        Proficiency,        // proficiency bonus
        Expertise,          // dupla proficiency
        Armor,              // páncél alap AC-je
        Shield,             // pajzs
        HeavyArmorPenalty,  // nehéz páncél kevés STR-rel: -10 láb
        Level               // a karakter szintjéből számolva
    }
}
