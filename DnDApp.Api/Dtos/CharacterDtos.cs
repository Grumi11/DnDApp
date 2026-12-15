using DnDApp.Api.Model;

namespace DnDApp.Api.Dtos
{
    // A nevek és leírások már a kért nyelven jönnek (Accept-Language fejléc).
    // DTO = amit az API kifelé küld. Nem az entitást adjuk ki közvetlenül,
    // hanem csak azt, ami a felületnek kell (és a számolt értékeket).
    // Szövegeket nem rakunk össze itt: a felület fordítja le őket (magyar / angol).

    public record CharacterListItemDto(int Id, string Name);

    public record AbilityDto(Ability Ability, int Base, int Score, int Modifier);

    public record ClassLevelDto(string Name, int Level);

    public record ModifierDto(ModifierTarget Target, ModifierType Type, int Value);

    public record WeaponInfoDto(
        WeaponCategory Category,
        int DamageDiceCount,
        int DamageDiceSides,
        DamageType DamageType,
        bool IsRanged,
        WeaponProperty Properties,
        AmmunitionType? AmmunitionType,
        int? RangeNormal = null,
        int? RangeLong = null);

    public record AmmunitionInfoDto(AmmunitionType AmmunitionType);

    public record ArmorInfoDto(
        ArmorCategory Category,
        int BaseArmorClass,
        int? MaxDexBonus,
        int? StrengthRequirement,
        bool StealthDisadvantage);

    public record ItemDto(
        int Id,
        string Name,
        string Kind,            // "Weapon", "Armor" vagy "Item"
        string? Icon,           // null = a felület a típusból találja ki
        WearSlot? WearSlot,
        EquipmentSlot? EquippedSlot,              // null = táskában
        List<EquipmentSlot> AllowedSlots,         // ide húzható (a felület ebből világítja ki a slotokat)
        Rarity Rarity,
        string Description,
        decimal Weight,         // darabonként
        int Quantity,
        int ValueInCopper,
        bool IsHomeBrew,
        WeaponInfoDto? Weapon,  // csak fegyvernél
        ArmorInfoDto? Armor,    // csak páncélnál / pajzsnál
        AmmunitionInfoDto? Ammunition, // csak különleges lőszernél
        List<ModifierDto> Modifiers,
        List<DiceDto> DamageBonuses,       // plusz sebzések találatkor
        List<ItemSpellInfoDto> Spells);    // varázslatok, amiket a tárgy ad

    // Egy tárgy varázslata. Id: az ItemSpell (vagy sablonnál ItemTemplateSpell) azonosítója
    // MaxCharges: null = töltet nélkül (a saját spellslotokból)
    public record ItemSpellInfoDto(int Id, int SpellId, string Name, int Level, int? MaxCharges, int ChargesUsed);

    public record CharacterSheetDto(
        int Id,
        string Name,
        string Race,
        List<ClassLevelDto> Classes,
        int Level,
        int ProficiencyBonus,
        int ArmorClass,
        int Speed,
        int MaxHitPoints,
        int CurrentHitPoints,
        int Copper,
        decimal CarryCapacity,  // STR × 15 (font / lb)
        List<AbilityDto> Abilities,
        List<ItemDto> Items);
}
