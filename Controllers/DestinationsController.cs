using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JordanInsider.Data;
using JordanInsider.Models;
using JordanInsider.Services;
namespace JordanInsider.Controllers
{
    public class DestinationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DestinationsController(ApplicationDbContext context)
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

        // 1) LIST: عرض كل الوجهات (مفتوحة للجميع)
        public async Task<IActionResult> Index()
        {
            var destinations = await _context.Destinations
                .AsNoTracking()
                .ToListAsync();

            var comments = await _context.Comments
     .AsNoTracking()
     .Where(c => c.ModerationStatus == "Approved")
     .OrderByDescending(c => c.TrustScore)
     .ThenByDescending(c => c.CreatedAt)
     .ToListAsync();

            ViewBag.Comments = comments;

            return View(destinations);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Add(
    int? eventId,
    int? destinationId,
    [FromForm] string userName,
    [FromForm] string text,
    [FromForm] string imageUrl)
        {
            Console.WriteLine("IMAGE: " + imageUrl); // 👈 Debug

            var comment = new Comment
            {
                EventId = eventId,
                DestinationId = destinationId,
                UserName = userName,
                Text = text,
                ImageUrl = imageUrl,
                CreatedAt = DateTime.Now
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok();
        }
        // 2) DETAILS: عرض وجهة واحدة (مفتوحة للجميع)
        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.Destinations
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DestinationId == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // 3) CREATE (GET): محمية
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToLogin();
            return View();
        }

        // 4) CREATE (POST): محمية
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Destination model)
        {
            if (!IsAdmin()) return RedirectToLogin();

            if (!ModelState.IsValid)
                return View(model);

            // إذا CreatedAt بالDB Default، مش ضروري، بس منيح نخليه واضح
            if (model.CreatedAt == default)
                model.CreatedAt = DateTime.Now;

            _context.Destinations.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // 5) EDIT (GET): محمية
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var item = await _context.Destinations.FindAsync(id);
            if (item == null) return NotFound();

            return View(item);
        }

        // 6) EDIT (POST): محمية
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Destination model)
        {
            if (!IsAdmin()) return RedirectToLogin();

            if (id != model.DestinationId) return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _context.Destinations.AnyAsync(x => x.DestinationId == id);
                if (!exists) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // 7) DELETE (GET): محمية
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var item = await _context.Destinations
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DestinationId == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // 8) DELETE (POST): محمية
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var item = await _context.Destinations.FindAsync(id);
            if (item == null) return NotFound();

            _context.Destinations.Remove(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using JordanInsider.Data;
//using JordanInsider.Models;
//using JordanInsider.Services;

//namespace JordanInsider.Controllers
//{
//    public class DestinationsController : Controller
//    {
//        private readonly ApplicationDbContext _context;

//        public DestinationsController(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        private bool IsAdmin()
//        {
//            var email = HttpContext.Session.GetString("UserEmail");
//            return !string.IsNullOrWhiteSpace(email) &&
//                   email.Equals("admin@jordan.com", StringComparison.OrdinalIgnoreCase);
//            //admin @jordan.com emile
//            //123456 password
//        }

//        private IActionResult RedirectToLogin()
//        {
//            return RedirectToAction("Login", "Account");
//        }

//        // 1) LIST: عرض كل الوجهات (مفتوحة للجميع)
//        public async Task<IActionResult> Index()
//        {
//            ViewBag.IsAdmin = IsAdmin();

//            var destinations = await _context.Destinations
//                .AsNoTracking()
//                .ToListAsync();

//            var comments = await _context.Comments
//                .AsNoTracking()
//                .Where(c => c.ModerationStatus == "Approved")
//                .OrderByDescending(c => c.TrustScore)
//                .ThenByDescending(c => c.CreatedAt)
//                .ToListAsync();

//            ViewBag.Comments = comments;

//            return View(destinations);
//        }

//        [HttpPost]
//        [IgnoreAntiforgeryToken]
//        public async Task<IActionResult> Add(
//    int? eventId,
//    int? destinationId,
//    [FromForm] string userName,
//    [FromForm] string text,
//    [FromForm] string imageUrl)
//        {
//            Console.WriteLine("IMAGE: " + imageUrl); // 👈 Debug

//            var comment = new Comment
//            {
//                EventId = eventId,
//                DestinationId = destinationId,
//                UserName = userName,
//                Text = text,
//                ImageUrl = imageUrl,
//                CreatedAt = DateTime.Now
//            };

//            _context.Comments.Add(comment);
//            await _context.SaveChangesAsync();

//            return Ok();
//        }
//        // 2) DETAILS: عرض وجهة واحدة (مفتوحة للجميع)
//        public async Task<IActionResult> Details(int id)
//        {
//            var item = await _context.Destinations
//                .AsNoTracking()
//                .FirstOrDefaultAsync(x => x.DestinationId == id);

//            if (item == null) return NotFound();
//            return View(item);
//        }

//        // 3) CREATE (GET): محمية
//        public IActionResult Create()
//        {
//            if (!IsAdmin()) return RedirectToLogin();
//            return View();
//        }

//        // 4) CREATE (POST): محمية
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(Destination model)
//        {
//            if (!IsAdmin()) return RedirectToLogin();

//            if (!ModelState.IsValid)
//                return View(model);

//            // إذا CreatedAt بالDB Default، مش ضروري، بس منيح نخليه واضح
//            if (model.CreatedAt == default)
//                model.CreatedAt = DateTime.Now;

//            _context.Destinations.Add(model);
//            await _context.SaveChangesAsync();

//            return RedirectToAction(nameof(Index));
//        }

//        // 5) EDIT (GET): محمية
//        public async Task<IActionResult> Edit(int id)
//        {
//            if (!IsAdmin()) return RedirectToLogin();

//            var item = await _context.Destinations.FindAsync(id);
//            if (item == null) return NotFound();

//            return View(item);
//        }

//        // 6) EDIT (POST): محمية
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, Destination model)
//        {
//            if (!IsAdmin()) return RedirectToLogin();

//            if (id != model.DestinationId) return BadRequest();

//            if (!ModelState.IsValid)
//                return View(model);

//            try
//            {
//                _context.Update(model);
//                await _context.SaveChangesAsync();
//            }
//            catch (DbUpdateConcurrencyException)
//            {
//                var exists = await _context.Destinations.AnyAsync(x => x.DestinationId == id);
//                if (!exists) return NotFound();
//                throw;
//            }

//            return RedirectToAction(nameof(Index));
//        }

//        // 7) DELETE (GET): محمية
//        public async Task<IActionResult> Delete(int id)
//        {
//            if (!IsAdmin()) return RedirectToLogin();

//            var item = await _context.Destinations
//                .AsNoTracking()
//                .FirstOrDefaultAsync(x => x.DestinationId == id);

//            if (item == null) return NotFound();
//            return View(item);
//        }

//        // 8) DELETE (POST): محمية
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            if (!IsAdmin()) return RedirectToLogin();

//            var item = await _context.Destinations.FindAsync(id);
//            if (item == null) return NotFound();

//            _context.Destinations.Remove(item);
//            await _context.SaveChangesAsync();

//            return RedirectToAction(nameof(Index));
//        }
//    }
//}
