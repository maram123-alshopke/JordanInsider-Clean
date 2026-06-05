using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JordanInsider.Data;
using JordanInsider.Models;
using JordanInsider.Services;


namespace JordanInsider.Controllers
{
    public class EventsController : Controller
    {
       
        
       
            private readonly ApplicationDbContext _context;
            private readonly IEmailService _emailService;

            public EventsController(ApplicationDbContext context, IEmailService emailService)
            {
                _context = context;
                _emailService = emailService;
            }

        // GET: Events
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .AsNoTracking()
                .OrderBy(e => e.StartDateTime)
                .ToListAsync();

            var comments = await _context.Comments
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Comments = comments;

            return View(events);
        }

        // GET: /Events/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var ev = await _context.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EventId == id);

            if (ev == null) return NotFound();
            return View(ev);
        }
        [HttpPost]
        

        [HttpPost]
        //[IgnoreAntiforgeryToken]
        public async Task<IActionResult> SubscribeNewsletter(string email)
        {
            if (string.IsNullOrEmpty(email))
                return BadRequest();

            var exists = await _context.NewsletterSubscribers
                .AnyAsync(x => x.Email == email);

            if (!exists)
            {
                _context.NewsletterSubscribers.Add(new NewsletterSubscriber
                {
                    Email = email
                });

                await _context.SaveChangesAsync();
            }

            return Ok();
        }


        // GET: /Events/Create
        public IActionResult Create()
        {
            return View(new Event { StartDateTime = DateTime.Now });
        }

        // POST: /Events/Create
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event model)
        {
            if (!ModelState.IsValid) return View(model);

            if (model.CreatedAt == default)
                model.CreatedAt = DateTime.Now;

            _context.Events.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Events/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            return View(ev);
        }

        // POST: /Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event model)
        {
            if (id != model.EventId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            _context.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Events/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EventId == id);

            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST: /Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
