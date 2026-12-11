using DnDApp.Api.Dtos;
using DnDApp.Api.Infrastructure;
using DnDApp.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DnDApp.Api.Controllers
{
    // Az akciók lap végpontjai: akciók listája, használat, HP, halálmentők, kör vége, pihenés
    [ApiController]
    [Route("api/characters/{id:int}")]
    public class ActionsController : ControllerBase
    {
        private readonly ActionsService _actions;

        public ActionsController(ActionsService actions)
        {
            _actions = actions;
        }

        // GET /api/characters/1/actions
        [HttpGet("actions")]
        public async Task<ActionResult<ActionsDto>> Get(int id)
        {
            var result = await _actions.GetAsync(id, Request.GetLanguage());
            return result == null ? NotFound() : result;
        }

        // POST /api/characters/1/actions/use   { "kind": "Spell", "refId": 5, "slotKey": "slot:3" }
        [HttpPost("actions/use")]
        public async Task<IActionResult> Use(int id, UseActionRequest request)
        {
            var error = await _actions.UseAsync(id, request);
            return error == null ? NoContent() : BadRequest(new { code = error });
        }

        // POST /api/characters/1/hp   { "mode": "Damage", "amount": 7 }
        [HttpPost("hp")]
        public async Task<IActionResult> ChangeHitPoints(int id, HitPointChangeRequest request) =>
            await _actions.ChangeHitPointsAsync(id, request) ? NoContent() : BadRequest(new { code = ActionErrors.InvalidRequest });

        // POST /api/characters/1/death-saves   { "successes": 1, "failures": 2 }
        [HttpPost("death-saves")]
        public async Task<IActionResult> DeathSaves(int id, DeathSavesRequest request) =>
            await _actions.SetDeathSavesAsync(id, request) ? NoContent() : NotFound();

        // POST /api/characters/1/turn/end
        [HttpPost("turn/end")]
        public async Task<IActionResult> EndTurn(int id) =>
            await _actions.EndTurnAsync(id) ? NoContent() : NotFound();

        // POST /api/characters/1/rest   { "type": "Short" }
        [HttpPost("rest")]
        public async Task<IActionResult> Rest(int id, RestRequest request) =>
            await _actions.RestAsync(id, request) ? NoContent() : BadRequest(new { code = ActionErrors.InvalidRequest });
    }
}
