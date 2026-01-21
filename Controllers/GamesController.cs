using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WypozyczalniaGier.Data;
using Microsoft.AspNetCore.Authorization;

namespace WypozyczalniaGier.Controllers;

[Authorize]
public class GamesController : Controller {
    private readonly ApplicationDbContext _context;
    public GamesController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var userId = _context.Users.FirstOrDefault(u => u.UserName == User.Identity.Name)?.Id;
        ViewBag.CurrentUserId = userId;

        var games = await _context.Games
            .Include(g => g.Genre)
            .Include(g => g.Rentals)
            .ToListAsync();

        return View(games);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View();

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Game game) {
        if (ModelState.IsValid) { 
            _context.Add(game);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(game);
    }
        public async Task<IActionResult> Rent(int id, int durationDays)
    {
        var game = await _context.Games.FindAsync(id);
        var userId = _context.Users.FirstOrDefault(u => u.UserName == User.Identity.Name)?.Id;

        if (game == null || userId == null) return NotFound();

        var rental = new Rental
        {
            GameId = id,
            UserId = userId,
            RentalDate = DateTime.Now,
            DurationDays = durationDays
        };

        _context.Rentals.Add(rental);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
        [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var game = await _context.Games.FindAsync(id);
        if (game == null) return NotFound();

        return View(game);
    }
        [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,MaxPlayers,GenreId")] Game game)
    {
        if (id != game.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(game);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(game);
    }

    [HttpGet]
    public async Task<IActionResult> EditRental(int id)
    {
        var rental = await _context.Rentals.Include(r => r.Game).FirstOrDefaultAsync(r => r.Id == id);
        if (rental == null) return NotFound();
        return View(rental);
    }

    [HttpPost]
    public async Task<IActionResult> EditRental(int id, int durationDays)
    {
        var rental = await _context.Rentals.FindAsync(id);
        if (rental == null) return NotFound();

        rental.DurationDays = durationDays;
        await _context.SaveChangesAsync();
        return RedirectToAction("MyRentals");
    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var game = await _context.Games
            .Include(g => g.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (game == null) return NotFound();

        return View(game);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var game = await _context.Games.FindAsync(id);
        if (game != null)
        {
            _context.Games.Remove(game);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
