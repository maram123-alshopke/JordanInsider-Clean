using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JordanInsider.Data;
using JordanInsider.Models;

namespace JordanInsider.Controllers
{
    public class MatchSpotsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MatchSpotsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /MatchSpots
        public async Task<IActionResult> Index()
        {
            var list = await _context.MatchSpots
                .AsNoTracking()
                .OrderByDescending(x => x.Rating)
                .ThenBy(x => x.Name)
                .ToListAsync();

            return View(list);
        }

        // GET: /MatchSpots/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.MatchSpots
                .AsNoTracking()
                .Include(x => x.MatchSpotFeatures)
                .FirstOrDefaultAsync(x => x.MatchSpotId == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // GET: /MatchSpots/Create
        public IActionResult Create()
        {
            var model = new MatchSpot
            {
                CreatedAt = DateTime.Now,
                Rating = 4.5m,
                HasBooking = false
            };
            return View(model);
        }

        // POST: /MatchSpots/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MatchSpot model)
        {
            if (!ModelState.IsValid) return View(model);

            if (model.CreatedAt == default)
                model.CreatedAt = DateTime.Now;

            _context.MatchSpots.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /MatchSpots/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.MatchSpots.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /MatchSpots/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MatchSpot model)
        {
            if (id != model.MatchSpotId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /MatchSpots/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.MatchSpots
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MatchSpotId == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /MatchSpots/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.MatchSpots.FindAsync(id);
            if (item == null) return NotFound();

            _context.MatchSpots.Remove(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
