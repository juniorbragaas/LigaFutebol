using LigaFutebol.Core.Services;
using LigaFutebol.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutebol.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly LigaDbContext _db;
        private readonly IScheduleService _service;
        public ScheduleController(LigaDbContext db, IScheduleService service) { _db = db; _service = service; }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate()
        {
            var teams = await _db.Teams.ToListAsync();
            if (!teams.Any()) return BadRequest("No teams registered.");

            var matches = _service.GenerateSchedule(teams).ToList();
            // Persist matches (simple approach: clear existing then add)
            _db.Matches.RemoveRange(_db.Matches);
            await _db.SaveChangesAsync();
            _db.Matches.AddRange(matches);
            await _db.SaveChangesAsync();

            return Ok(new { rounds = matches.Select(m => m.Round).Distinct().Count(), games = matches.Count });
        }

        [HttpGet("matches")]
        public async Task<IActionResult> Matches() => Ok(await _db.Matches.OrderBy(m => m.Round).ToListAsync());
    }
}
