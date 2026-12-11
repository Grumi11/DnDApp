namespace DnDApp.Api.Model
{
    // Konkrét hely a karakteren, ahová egy tárgy fel van véve (Item.EquippedSlot).
    public enum EquipmentSlot
    {
        Head,
        Face,
        Throat,
        Shoulders,
        Body,
        Torso,
        Arms,
        Hands,
        Waist,
        Feet,
        Ring1,
        Ring2,

        // Közelharci szett
        MainHand,
        OffHand,

        // Távolsági szett
        RangedMainHand,
        RangedOffHand
    }
}
