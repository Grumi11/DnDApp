using DnDApp.Api.Model;
using DnDApp.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DnDApp.Api.Controllers
{
    [ApiController]
    [Route("api/items")]
    public class ItemsController : ControllerBase
    {
        private readonly InventoryService _inventory;

        public ItemsController(InventoryService inventory)
        {
            _inventory = inventory;
        }

        // POST /api/items/5/equip              → magától választ helyet
        // POST /api/items/5/equip?slot=OffHand  → konkrét helyre (mozgatás slotok között is így megy)
        [HttpPost("{id:int}/equip")]
        public async Task<IActionResult> Equip(int id, [FromQuery] EquipmentSlot? slot)
        {
            var error = await _inventory.EquipAsync(id, slot);
            return error == null ? NoContent() : BadRequest(new { code = error });
        }

        // POST /api/items/5/unequip
        [HttpPost("{id:int}/unequip")]
        public async Task<IActionResult> Unequip(int id)
        {
            var error = await _inventory.UnequipAsync(id);
            return error == null ? NoContent() : BadRequest(new { code = error });
        }
    }
}
