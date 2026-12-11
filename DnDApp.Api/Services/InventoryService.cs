using DnDApp.Api.Data;
using DnDApp.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Services
{
    // Hibakódok. Kódot adunk vissza, nem szöveget, mert a felület fordítja le (magyar / angol).
    public static class InventoryErrors
    {
        public const string ItemNotFound = "ItemNotFound";
        public const string NotEquippable = "NotEquippable";
        public const string WrongSlot = "WrongSlot";
        public const string OffHandNeedsLight = "OffHandNeedsLight";
    }

    // Tárgyak felvétele / mozgatása / levétele. Visszatérési érték: null, ha sikerült, különben hibakód.
    public class InventoryService
    {
        private readonly AppDbContext _db;

        public InventoryService(AppDbContext db)
        {
            _db = db;
        }

        // slot = null: magától választ helyet (lehetőleg üreset)
        public async Task<string?> EquipAsync(int itemId, EquipmentSlot? slot)
        {
            var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == itemId);
            if (item == null) return InventoryErrors.ItemNotFound;

            var allowed = EquipmentRules.AllowedSlots(item);
            if (allowed.Count == 0) return InventoryErrors.NotEquippable;

            // A többi felvett tárgy ugyanabban az inventoryban
            var others = await _db.Items
                .Where(i => i.InventoryId == item.InventoryId && i.EquippedSlot != null && i.Id != item.Id)
                .ToListAsync();
            Item? At(EquipmentSlot s) => others.FirstOrDefault(i => i.EquippedSlot == s);

            EquipmentSlot target;
            if (slot is EquipmentSlot requested)
            {
                if (!allowed.Contains(requested)) return InventoryErrors.WrongSlot;
                target = requested;
            }
            else
            {
                // Az első üres hely, ahová szabályosan mehet; ha nincs ilyen, az első megengedett
                target = allowed.FirstOrDefault(s => At(s) == null && FitsNextToOtherHand(item, s, At), allowed[0]);
            }

            // Mellékkézbe fegyvert csak Light fegyver mellé (ezt nem oldjuk fel automatikusan, hibát adunk)
            if (EquipmentRules.IsOffHand(target) && item is Weapon
                && !EquipmentRules.HandsCompatible(At(EquipmentRules.OtherHand(target)), item))
            {
                return InventoryErrors.OffHandNeedsLight;
            }

            var from = item.EquippedSlot;
            var occupant = At(target);
            if (occupant != null)
            {
                // Ha a tárgy egy másik slotból jött, és az ott lévő odaférne: csere (pl. két gyűrű, két tőr)
                bool canSwap = from is EquipmentSlot f && EquipmentRules.AllowedSlots(occupant).Contains(f);
                occupant.EquippedSlot = canSwap ? from : null;
            }
            item.EquippedSlot = target;

            // Kezek: ami az új helyzetben nem fér meg az éppen felvett tárgy mellett, az lekerül
            if (EquipmentRules.IsHandSlot(target))
            {
                var otherHand = others.FirstOrDefault(i => i.EquippedSlot == EquipmentRules.OtherHand(target));
                bool targetIsMain = !EquipmentRules.IsOffHand(target);
                var main = targetIsMain ? item : otherHand;
                var off = targetIsMain ? otherHand : item;

                if (otherHand != null && !EquipmentRules.HandsCompatible(main, off))
                    otherHand.EquippedSlot = null;
            }

            await _db.SaveChangesAsync();
            return null;
        }

        public async Task<string?> UnequipAsync(int itemId)
        {
            var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == itemId);
            if (item == null) return InventoryErrors.ItemNotFound;

            item.EquippedSlot = null;
            await _db.SaveChangesAsync();
            return null;
        }

        // Automatikus helyválasztásnál: ne tegyük olyan kézbe, ahol a másik kézzel ütközne
        private static bool FitsNextToOtherHand(Item item, EquipmentSlot slot, Func<EquipmentSlot, Item?> at)
        {
            if (!EquipmentRules.IsHandSlot(slot)) return true;
            var other = at(EquipmentRules.OtherHand(slot));
            return EquipmentRules.IsOffHand(slot)
                ? EquipmentRules.HandsCompatible(other, item)
                : EquipmentRules.HandsCompatible(item, other);
        }
    }
}
