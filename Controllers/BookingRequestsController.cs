using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using JordanInsider.Data;
using JordanInsider.Models;
using JordanInsider.Services;

namespace JordanInsider.Controllers
{
    public class BookingRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly StripeCheckoutService _stripeCheckoutService;

        public BookingRequestsController(ApplicationDbContext context, StripeCheckoutService stripeCheckoutService)
        {
            _context = context;
            _stripeCheckoutService = stripeCheckoutService;
        }

        // DropDown للكباتن
        private async Task PopulateDriversDropDown(int? selectedDriverId = null)
        {
            var drivers = await _context.Drivers
                .AsNoTracking()
                .OrderByDescending(d => d.IsVerified == true)
                .ThenByDescending(d => d.Rating ?? 0)
                .ThenBy(d => d.FullName)
                .ToListAsync();

            ViewBag.DriverId = new SelectList(drivers, "DriverId", "FullName", selectedDriverId);
        }

        private static void CalculateBookingPayments(BookingRequests model)
        {
            model.PlatformCommission = Math.Round(model.TripPrice * 0.10m, 2);
            model.DepositAmount = Math.Round(model.TripPrice * 0.20m, 2);

            if (string.IsNullOrWhiteSpace(model.CancellationPolicy))
                model.CancellationPolicy = "Full deposit refund up to 24 hours before the trip. No refund for late cancellation.";
        }

        // GET: /BookingRequests
        public async Task<IActionResult> Index()
        {
            var list = await _context.BookingRequests
                .AsNoTracking()
                .Include(x => x.Driver)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return View(list);
        }

        // GET: /BookingRequests/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.BookingRequests
                .AsNoTracking()
                .Include(x => x.Driver)
                .FirstOrDefaultAsync(x => x.BookingRequestId == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // GET: /BookingRequests/Create?driverId=3
        public async Task<IActionResult> Create(int? driverId)
        {
            await PopulateDriversDropDown(driverId);
            var selectedDriver = driverId.HasValue
                ? await _context.Drivers.AsNoTracking().FirstOrDefaultAsync(d => d.DriverId == driverId.Value)
                : null;

            var model = new BookingRequests
            {
                DriverId = driverId ?? 0,
                TripDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
                Passengers = 1,
                TripPrice = selectedDriver?.StartingTripPrice ?? 0,
                Status = "Pending",
                CreatedAt = DateTime.Now,
                DepositStatus = "Unpaid",
                RefundStatus = "NotRequested"
            };

            return View(model);
        }

        // POST: /BookingRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingRequests model, string paymentMethod = "Cash")
        {
            if (!ModelState.IsValid)
            {
                // هون بتعرف 100% إذا المشكلة Validation
                await PopulateDriversDropDown(model.DriverId);
                return View(model);
            }

            if (model.CreatedAt == default)
                model.CreatedAt = DateTime.Now;

            if (string.IsNullOrWhiteSpace(model.Status))
                model.Status = "Pending";

            model.PaymentReference = null;
            model.DepositStatus = "Unpaid";
            //model.UserId = HttpContext.Session.GetInt32("UserId");
            CalculateBookingPayments(model);
            model.RefundStatus = "NotRequested";
            //_context.Entry(model).Property("UserId").IsModified = false;
            _context.BookingRequests.Add(model);
            await _context.SaveChangesAsync();

            if (paymentMethod == "Card")
            {
                try
                {
                    var checkoutUrl = await _stripeCheckoutService.CreateBookingCheckoutUrlAsync(model);
                    return Redirect(checkoutUrl);
                }
                catch (Exception ex)
                {
                    TempData["PaymentError"] = ex.Message;
                    return RedirectToAction("Details", new { id = model.BookingRequestId });
                }
            }

            return RedirectToAction("Index");
        }


        // GET: /BookingRequests/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.BookingRequests.FindAsync(id);
            if (item == null) return NotFound();

            await PopulateDriversDropDown(item.DriverId);
            return View(item);
        }

        // POST: /BookingRequests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookingRequests model)
        {
            if (id != model.BookingRequestId) return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateDriversDropDown(model.DriverId);
                return View(model);
            }

            var existing = await _context.BookingRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.BookingRequestId == id);

            if (existing == null)
                return NotFound();

            model.PaymentReference = existing.PaymentReference;
            model.DepositStatus = existing.DepositStatus;
            CalculateBookingPayments(model);
            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /BookingRequests/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.BookingRequests
                .AsNoTracking()
                .Include(x => x.Driver)
                .FirstOrDefaultAsync(x => x.BookingRequestId == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /BookingRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.BookingRequests.FindAsync(id);
            if (item == null) return NotFound();

            _context.BookingRequests.Remove(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}