using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WypozyczalniaGier.Data;

namespace WypozyczalniaGier.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GamesApiController : ControllerBase {
    private readonly ApplicationDbContext _context;
    public GamesApiController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Game>>> GetGames() => await _context.Games.ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Game>> PostGame(Game game) {
        _context.Games.Add(game);
        await _context.SaveChangesAsync();
        return Ok(game);
    }
}