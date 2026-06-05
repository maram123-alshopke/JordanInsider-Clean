using JordanInsider.Data;
using JordanInsider.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JordanInsider.Controllers;

public class GroupTravelController : Controller
{
    private readonly ApplicationDbContext _context;

    public GroupTravelController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? destination, string? interest)
    {
        var query = _context.GroupTravelOpportunities
            .AsNoTracking()
            .Where(x => x.Status == "Open" && x.TripDate >= DateTime.Today);

        if (!string.IsNullOrWhiteSpace(destination))
            query = query.Where(x => x.DestinationName.Contains(destination));

        if (!string.IsNullOrWhiteSpace(interest))
            query = query.Where(x => x.Interests.Contains(interest));

        var opportunities = await query
            .OrderBy(x => x.TripDate)
            .ThenByDescending(x => x.AvailableSeats)
            .ToListAsync();

        return View(opportunities);
    }

    public async Task<IActionResult> Details(int id)
    {
        var opportunity = await _context.GroupTravelOpportunities
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.GroupTravelOpportunityId == id);

        if (opportunity == null)
            return NotFound();

        return View(opportunity);
    }

    public IActionResult Create()
    {
        return View(new GroupTravelOpportunity
        {
            TripDate = DateTime.Today.AddDays(3).AddHours(9),
            AvailableSeats = 1,
            PricePerPerson = 0,
            SourcePlatform = "JordanInsider Partner",
            RequiresConsentToShareContact = true,
            PrivacyNote = "We share traveler contact with the organizer only after consent.",
            Status = "Open",
            Languages = "English, Arabic"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GroupTravelOpportunity model)
    {
        if (string.IsNullOrWhiteSpace(model.Title) ||
            string.IsNullOrWhiteSpace(model.DestinationName) ||
            string.IsNullOrWhiteSpace(model.OrganizerName) ||
            string.IsNullOrWhiteSpace(model.ContactInfo))
        {
            ModelState.AddModelError("", "Please fill title, destination, organizer, and contact info.");
        }

        if (!ModelState.IsValid)
            return View(model);

        if (string.IsNullOrWhiteSpace(model.Languages))
            model.Languages = "English";

        if (string.IsNullOrWhiteSpace(model.Status))
            model.Status = "Open";

        model.CreatedAt = DateTime.Now;

        _context.GroupTravelOpportunities.Add(model);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(int groupTravelOpportunityId, string travelerName, string contactInfo, int seatsRequested, bool consentToShareContact)
    {
        if (!consentToShareContact)
        {
            TempData["BookingMessage"] = "You must agree before we share your contact with the trip organizer.";
            return RedirectToAction(nameof(Details), new { id = groupTravelOpportunityId });
        }

        if (string.IsNullOrWhiteSpace(travelerName) || string.IsNullOrWhiteSpace(contactInfo) || seatsRequested < 1)
        {
            TempData["BookingMessage"] = "Please enter your name, contact info, and valid seats.";
            return RedirectToAction(nameof(Details), new { id = groupTravelOpportunityId });
        }

        var opportunity = await _context.GroupTravelOpportunities
            .FirstOrDefaultAsync(x => x.GroupTravelOpportunityId == groupTravelOpportunityId);

        if (opportunity == null)
            return NotFound();

        if (opportunity.AvailableSeats < seatsRequested)
        {
            TempData["BookingMessage"] = "Not enough seats available.";
            return RedirectToAction(nameof(Details), new { id = groupTravelOpportunityId });
        }

        var booking = new GroupTravelBooking
        {
            GroupTravelOpportunityId = groupTravelOpportunityId,
            UserId = HttpContext.Session.GetInt32("UserId"),
            TravelerName = travelerName.Trim(),
            ContactInfo = contactInfo.Trim(),
            SeatsRequested = seatsRequested,
            ConsentToShareContact = consentToShareContact,
            Status = "Requested",
            CreatedAt = DateTime.Now
        };

        opportunity.AvailableSeats -= seatsRequested;
        if (opportunity.AvailableSeats == 0)
            opportunity.Status = "Full";

        _context.GroupTravelBookings.Add(booking);
        await _context.SaveChangesAsync();

        TempData["BookingMessage"] = "Booking request sent. The organizer source and contact are shown on this page.";
        return RedirectToAction(nameof(Details), new { id = groupTravelOpportunityId });
    }
}