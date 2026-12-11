using DnDApp.Api.Model;

namespace DnDApp.Api.Dtos
{
    // A statok oldal adatai. Minden számolt értékhez jár a levezetése (Sources),
    // hogy a felület koppintásra meg tudja mutatni, miből jön ki.

    // Egy tétel a levezetésben, pl. (Item, "Az ogreerő kesztyűje", SetTo, 19)
    // Applied = false: nem számít bele (pl. SetTo 19, de az érték már amúgy is nagyobb)
    public record StatSourceDto(StatSourceKind Kind, string? Name, ModifierType Type, int Value, bool Applied = true);

    public record AbilityStatDto(Ability Ability, int Base, int Score, int Modifier, List<StatSourceDto> Sources);

    // Key: ArmorClass, Initiative, Speed, MaxHitPoints, ProficiencyBonus, PassivePerception
    public record ValueStatDto(string Key, int Value, List<StatSourceDto> Sources);

    public record SavingThrowDto(Ability Ability, int Value, bool IsProficient, List<StatSourceDto> Sources);

    // Name: a skill angol neve (pl. "Stealth"), a felület fordítja
    public record SkillDto(string Name, Ability Ability, int Value, bool IsProficient, bool HasExpertise, List<StatSourceDto> Sources);

    // Honnan van egy jártasság (pl. Class "Harcos", Race "Hegyi törpe")
    public record SourceRefDto(StatSourceKind Kind, string? Name);

    public record ProficiencyDto(
        ProficiencyType Type,
        string Name,
        ArmorCategory? ArmorCategory,
        WeaponCategory? WeaponCategory,
        List<SourceRefDto> Sources);

    public record FeatureDto(string Name, string Description, SourceRefDto Source, int? Level);

    public record CharacterStatsDto(
        int Id,
        string Name,
        string Race,
        List<ClassLevelDto> Classes,
        int Level,
        int CurrentHitPoints,
        List<AbilityStatDto> Abilities,
        List<ValueStatDto> Combat,
        List<SavingThrowDto> SavingThrows,
        List<SkillDto> Skills,
        List<ProficiencyDto> Proficiencies,
        List<FeatureDto> Features);
}
