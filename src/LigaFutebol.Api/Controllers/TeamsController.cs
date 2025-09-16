using LigaFutebol.Core.Entities;
using LigaFutebol.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutebol.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamsController : ControllerBase
    {
        private readonly LigaDbContext _db;
        public TeamsController(LigaDbContext db) { _db = db; }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Team team)
        {
            if (string.IsNullOrWhiteSpace(team.Name)) return BadRequest("Name required");
            _db.Teams.Add(team);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = team.Id }, team);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Teams.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var t = await _db.Teams.FindAsync(id);
            if (t == null) return NotFound();
            return Ok(t);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            // Buscar o time pelo Id
            var team = await _db.Teams.FindAsync(id);
            if (team == null) return NotFound();

            // Remover do contexto
            _db.Teams.Remove(team);
            await _db.SaveChangesAsync();

            // Retornar NoContent para indicar sucesso
            return NoContent();
        }

    }
}
