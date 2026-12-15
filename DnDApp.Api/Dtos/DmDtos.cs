using DnDApp.Api.Model;

namespace DnDApp.Api.Dtos
{
    // ===================== DM: tárgygenerátor =====================

    // Egy sablon a katalógusban. Kind: Weapon, Armor, Ammunition, Consumable, Item
    // NameEn / NameHu: a generátor ebből rakja össze az új nevet (pl. "+1 Longsword" / "+1 Hosszú kard")
    public record ItemTemplateDto(
        int Id,
        string Name,
        string NameEn,
        string NameHu,
        string Kind,
        string? Icon,
        WearSlot? WearSlot,
        Rarity Rarity,
        decimal Weight,
        int ValueInCopper,
        bool IsHomeBrew,
        string Description,
        WeaponInfoDto? Weapon,
        ArmorInfoDto? Armor,
        AmmunitionInfoDto? Ammunition,
        DiceDto? Heal,
        List<ModifierDto> Modifiers,
        List<DiceDto> DamageBonuses,
        List<ItemSpellInfoDto> Spells);

    // A varázslat katalógus (a generátorban ebből lehet varázslatot tenni egy tárgyra)
    public record SpellListDto(int Id, string Name, int Level, SpellSchool School);

    // Varázslat a generált tárgyra. MaxCharges: null = töltet nélkül (a viselő saját spellslotjaiból)
    public record GenerateItemSpellDto(int SpellId, int? MaxCharges);

    // Hová kerülhet a tárgy (karakter táskája, láda, boltos). OwnerName: a karakter / NPC neve
    public record InventoryListDto(int Id, string Name, InventoryType Type, string? OwnerName);

    // Új tárgy generálása egy sablonból.
    // Name / Description: {"en": "...", "hu": "..."}; ha üres, a sablonéból készül (enchanttal: "+1 ...")
    // Rarity: null = automatikus az enchantból
    // Modifiers: plusz bónuszok a sablonéi mellé (pl. +1 AC, Erő = 19)
    // DamageBonuses: fegyvernél / lőszernél plusz sebzések találatkor (több is lehet)
    // Spells: varázslatok, amiket a tárgy ad
    public record GenerateItemRequest(
        int TemplateId,
        int InventoryId,
        int Enchantment,
        Rarity? Rarity,
        Dictionary<string, string>? Name,
        Dictionary<string, string>? Description,
        List<ModifierDto>? Modifiers,
        List<DiceDto>? DamageBonuses,
        List<GenerateItemSpellDto>? Spells,
        int Quantity,
        int? ValueInCopper,
        bool IsHomeBrew);
}
