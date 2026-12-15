using DnDApp.Api.Dtos;
using DnDApp.Api.Infrastructure;
using DnDApp.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DnDApp.Api.Controllers
{
    // DM végpontok a tárgygenerátorhoz.
    // (Jogosultság még nincs: a regisztrációnál majd csak a kampány DM-je érheti el.)
    [ApiController]
    [Route("api")]
    public class DmController : ControllerBase
    {
        private readonly ItemGeneratorService _generator;

        public DmController(ItemGeneratorService generator)
        {
            _generator = generator;
        }

        // GET /api/item-templates → a teljes sablon katalógus
        [HttpGet("item-templates")]
        public async Task<List<ItemTemplateDto>> GetTemplates() =>
            await _generator.GetTemplatesAsync(Request.GetLanguage());

        // GET /api/spells → a varázslat katalógus (tárgyra tehető varázslatokhoz)
        [HttpGet("spells")]
        public async Task<List<SpellListDto>> GetSpells() =>
            await _generator.GetSpellsAsync(Request.GetLanguage());

        // GET /api/inventories → hová lehet tárgyat adni (karakterek, ládák, boltosok)
        [HttpGet("inventories")]
        public async Task<List<InventoryListDto>> GetInventories() =>
            await _generator.GetInventoriesAsync();

        // GET /api/inventories/3/items → egy inventory tartalma
        [HttpGet("inventories/{id:int}/items")]
        public async Task<ActionResult<List<ItemDto>>> GetInventoryItems(int id)
        {
            var items = await _generator.GetInventoryItemsAsync(id, Request.GetLanguage());
            return items == null ? NotFound() : items;
        }

        // POST /api/items/generate → új tárgy sablonból, egyből a kiválasztott inventoryba
        [HttpPost("items/generate")]
        public async Task<IActionResult> Generate(GenerateItemRequest request)
        {
            var (id, error) = await _generator.GenerateAsync(request);
            return error == null ? Ok(new { id }) : BadRequest(new { code = error });
        }

        // DELETE /api/items/12 → tárgy törlése (pl. elírtad a generálásnál)
        [HttpDelete("items/{id:int}")]
        public async Task<IActionResult> DeleteItem(int id) =>
            await _generator.DeleteItemAsync(id) ? NoContent() : NotFound();
    }
}
