using DnDApp.Api.Model;

namespace DnDApp.Api.Services
{
    // Melyik tárgy melyik slotba mehet. Csak a tárgy saját tulajdonságait nézi;
    // a többi felvett tárgytól függő szabályokat (pl. kétkezes fegyver) az InventoryService kezeli.
    public static class EquipmentRules
    {
        public static List<EquipmentSlot> AllowedSlots(Item item)
        {
            switch (item.WearSlot)
            {
                case null:
                    return new();

                case WearSlot.Ring:
                    return new() { EquipmentSlot.Ring1, EquipmentSlot.Ring2 };

                case WearSlot.Hand:
                    if (item is Weapon w)
                    {
                        // Light fegyver mellékkézbe is mehet (két fegyveres harc)
                        if (w.IsRanged)
                            return w.IsLight
                                ? new() { EquipmentSlot.RangedMainHand, EquipmentSlot.RangedOffHand }
                                : new() { EquipmentSlot.RangedMainHand };
                        return w.IsLight
                            ? new() { EquipmentSlot.MainHand, EquipmentSlot.OffHand }
                            : new() { EquipmentSlot.MainHand };
                    }
                    if (item is Armor { Category: ArmorCategory.Shield })
                        return new() { EquipmentSlot.OffHand };

                    // Egyéb kézben tartott tárgy (pl. fáklya): inkább a mellékkézbe
                    return new() { EquipmentSlot.OffHand, EquipmentSlot.MainHand };

                default:
                    // Head → Head, Body → Body, ... (a két enum ezeknél azonos nevű)
                    return new() { Enum.Parse<EquipmentSlot>(item.WearSlot.Value.ToString()) };
            }
        }

        public static bool IsHandSlot(EquipmentSlot slot) =>
            slot is EquipmentSlot.MainHand or EquipmentSlot.OffHand
                 or EquipmentSlot.RangedMainHand or EquipmentSlot.RangedOffHand;

        public static bool IsOffHand(EquipmentSlot slot) =>
            slot is EquipmentSlot.OffHand or EquipmentSlot.RangedOffHand;

        // A kéz párja: MainHand ↔ OffHand, RangedMainHand ↔ RangedOffHand
        public static EquipmentSlot OtherHand(EquipmentSlot slot) => slot switch
        {
            EquipmentSlot.MainHand => EquipmentSlot.OffHand,
            EquipmentSlot.OffHand => EquipmentSlot.MainHand,
            EquipmentSlot.RangedMainHand => EquipmentSlot.RangedOffHand,
            EquipmentSlot.RangedOffHand => EquipmentSlot.RangedMainHand,
            _ => throw new ArgumentException("Nem kéz slot", nameof(slot))
        };

        // Mellékkézben fegyver csak akkor lehet, ha ő is és a főkézben lévő fegyver is Light
        public static bool HandsCompatible(Item? main, Item? off)
        {
            if (main is Weapon { IsTwoHanded: true } && off != null) return false;
            if (off is Weapon offWeapon)
            {
                if (!offWeapon.IsLight) return false;
                if (main is Weapon mainWeapon && !mainWeapon.IsLight) return false;
            }
            return true;
        }
    }
}
