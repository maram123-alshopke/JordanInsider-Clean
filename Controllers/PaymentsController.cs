using JordanInsider.Data;
using JordanInsider.Services;
using Microsoft.AspNetCore.Mvc;

namespace JordanInsider.Controllers;

public class PaymentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly StripeCheckoutService _stripeCheckoutService;

    public PaymentsController(ApplicationDbContext context, StripeCheckoutService stripeCheckoutService)
    {
        _context = context;
        _stripeCheckoutService = stripeCheckoutService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PayBookingDeposit(int bookingId)
    {
        var booking = await _context.BookingRequests.FindAsync(bookingId);
        if (booking == null)
            return NotFound();

        if (booking.DepositStatus == "Paid")
        {
            TempData["PaymentSuccess"] = "This booking is already paid.";
            return RedirectToAction("Details", "BookingRequests", new { id = bookingId });
        }

        try
        {
            var checkoutUrl = await _stripeCheckoutService.CreateBookingCheckoutUrlAsync(booking);
            return Redirect(checkoutUrl);
        }
        catch (Exception ex)
        {
            TempData["PaymentError"] = ex.Message;
            return RedirectToAction("Details", "BookingRequests", new { id = bookingId });
        }
    }

    public async Task<IActionResult> Success(int bookingId, string session_id)
    {
        var booking = await _context.BookingRequests.FindAsync(bookingId);
        if (booking == null)
            return NotFound();

        booking.DepositStatus = "Paid";
        booking.PaymentReference = session_id;
        booking.Status = booking.Status == "Pending" ? "Approved" : booking.Status;

        await _context.SaveChangesAsync();

        TempData["PaymentSuccess"] = "Card payment completed successfully.";
        return RedirectToAction("Details", "BookingRequests", new { id = bookingId });
    }
}