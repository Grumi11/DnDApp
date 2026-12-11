using DnDApp.Api.Data;
using DnDApp.Api.Dtos;
using DnDApp.Api.Infrastructure;
using DnDApp.Api.Model;
using DnDApp.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Controllers
{
    [ApiController]
    [Route("api/characters")]
    public class CharactersController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly CharacterStatsService _stats;

        public CharactersController(AppDbContext db, CharacterStatsService stats)
        {
            _db = db;
            _stats = stats;
        }

        // GET /api/characters
        [HttpGet]
        public async Task<List<CharacterListItemDto>> GetAll()
        {
            return await _db.Characters
                .OrderBy(c => c.Name)
                .Select(c => new CharacterListItemDto(c.Id, c.Name))
                .ToListAsync();
        }

        // GET /api/characters/1/sheet → karakterlap számolt értékekkel és az inventoryval
        // A nevek nyelve az "Accept-Language" fejlécből jön (hu / en)
        [HttpGet("{id:int}/sheet")]
        public async Task<ActionResult<CharacterSheetDto>> GetSheet(int id)
        {
            var character = await _db.Characters
                .WithEverything()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (character == null) return NotFound();

            return _stats.BuildSheet(character, Request.GetLanguage());
        }

        // GET /api/characters/1/stats → a statok oldal: minden érték a levezetésével együtt
        [HttpGet("{id:int}/stats")]
        public async Task<ActionResult<CharacterStatsDto>> GetStats(int id)
        {
            var character = await _db.Characters
                .WithEverything()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (character == null) return NotFound();

            // Az összes skill és mentődobás, hogy azokat is listázzuk, amikben nem jártas
            var catalog = await _db.Proficiencies
                .Where(p => p.Type == ProficiencyType.Skill || p.Type == ProficiencyType.SavingThrow)
                .ToListAsync();

            return _stats.BuildStats(character, catalog, Request.GetLanguage());
        }
    }
}
