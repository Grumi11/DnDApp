using DnDApp.Api.Model;

namespace DnDApp.Api.Dtos
{
    // ===================== Akciók lap (lekérdezés) =====================

    // A kör állapota
    public record EconomyDto(bool ActionUsed, bool BonusActionUsed, bool ReactionUsed);

    // Erőforrás: spellslot ("slot:1"), pact slot ("pact"), képesség ("feature:12"), tárgy töltetei ("itemspell:5")
    // Kind: SpellSlot, PactSlot, Feature, ItemCharges
    public record ResourceDto(string Key, string Kind, string? Name, int? SlotLevel, int Max, int Used, RechargeType Recharge);

    // Sebzés vagy gyógyítás kockákkal: pl. 1d8 + 3 slashing
    public record DiceDto(int Count, int Sides, int Bonus, DamageType? Type);

    // Választható különleges lőszer egy távolsági támadáshoz
    public record AmmoOptionDto(int ItemId, string Name, int Quantity, List<DiceDto> ExtraDamage, string? Icon, Rarity Rarity);

    // Egy akció a listában.
    // Kind: Weapon, Unarmed, Spell, ItemSpell, Feature, Item
    // RefId: a fegyver / spell / tárgy-varázslat (ItemSpell) / képesség / tárgy azonosítója (a használatnál ezt küldjük vissza)
    public record ActionEntryDto(
        string Kind,
        int? RefId,
        string Name,
        string? Icon,
        Rarity Rarity,
        ActionCost Cost,
        EquipmentSlot? Hand,           // fegyvernél: melyik kézben van
        int? RangeNormal,              // lábban
        int? RangeLong,
        int? AttackBonus,              // támadó dobás bónusz (fegyver, spell támadás)
        int? SaveDc,                   // mentő nehézség (pl. Fireball)
        Ability? SaveAbility,
        DiceDto? Damage,
        DiceDto? Heal,
        int? SpellLevel,               // 0 = cantrip
        int? AreaRadiusFeet,
        bool Concentration,
        string? ResourceKey,           // képességnél: melyik erőforrást fogyasztja
        int? Quantity,                 // tárgynál: hány darab van
        List<AmmoOptionDto> AmmoOptions,
        string Description,
        List<DiceDto>? ExtraDamage = null);  // fegyvernél: plusz sebzések találatkor (pl. +1d6 fire, +1d4 poison)

    public record ActionsDto(
        int Id,
        string Name,
        int CurrentHitPoints,
        int MaxHitPoints,
        int TemporaryHitPoints,
        int DeathSaveSuccesses,
        int DeathSaveFailures,
        int Speed,
        EconomyDto Economy,
        List<ResourceDto> Resources,
        List<ActionEntryDto> Actions);

    // ===================== Akciók lap (műveletek) =====================

    // Egy akció használata.
    // Kind: Weapon, Unarmed, Spell, ItemSpell, Feature, Item, Basic
    // Basic: az általános akciók (Dash, Hide...) – ezeknél a Cost-ot a felület küldi
    // SlotKey: spellnél melyik slotból ("slot:3" vagy "pact"); AmmoItemId: különleges lőszer;
    // Amount: gyógyításnál a dobott érték
    public record UseActionRequest(
        string Kind,
        int? RefId,
        ActionCost? Cost,
        string? SlotKey,
        int? AmmoItemId,
        int? Amount);

    // HP módosítás. Mode: Damage, Heal, Temp
    public record HitPointChangeRequest(string Mode, int Amount);

    public record DeathSavesRequest(int Successes, int Failures);

    // Type: Short, Long
    public record RestRequest(string Type);
}
