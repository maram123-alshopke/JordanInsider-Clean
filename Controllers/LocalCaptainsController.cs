using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JordanInsider.Data;
using JordanInsider.Models;

namespace JordanInsider.Controllers
{
    public class LocalCaptainsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LocalCaptainsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            return !string.IsNullOrWhiteSpace(email) &&
                   email.Equals("admin@jordan.com", StringComparison.OrdinalIgnoreCase);
            //admin @jordan.com emile
            //123456 password
        }
        private IActionResult RedirectToLogin()
        {
            return RedirectToAction("Login", "Account");
        }


        // GET: /LocalCaptains
        public async Task<IActionResult> Index()
        {
            var list = await _context.Drivers
                .AsNoTracking()
                .OrderByDescending(x => x.IsVerified == true)
                .ThenByDescending(x => x.Rating ?? 0)
                .ToListAsync();

            return View(list);
        }

        // GET: /LocalCaptains/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.Drivers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DriverId == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // GET: /LocalCaptains/Create
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToLogin();


            var model = new Driver
            {
                CreatedAt = DateTime.Now,
                Rating = 5,
                IsVerified = false
            };
            return View(model);
        }

        // POST: /LocalCaptains/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Driver model)
        {

            if (!IsAdmin()) return RedirectToLogin();

            if (!ModelState.IsValid) return View(model);

            if (model.CreatedAt == default || model.CreatedAt == null)
                model.CreatedAt = DateTime.Now;

            model.Rating ??= 0;
            model.IsVerified = false;

            _context.Drivers.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /LocalCaptains/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var item = await _context.Drivers.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /LocalCaptains/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Driver model)
        {
            if (!IsAdmin()) return RedirectToLogin();

            if (id != model.DriverId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            model.Rating ??= 0;
            model.IsVerified = false;
            model.CreatedAt ??= DateTime.Now;

            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /LocalCaptains/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var item = await _context.Drivers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DriverId == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /LocalCaptains/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var item = await _context.Drivers.FindAsync(id);
            if (item == null) return NotFound();

            _context.Drivers.Remove(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}