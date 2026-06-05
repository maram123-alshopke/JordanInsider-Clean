using Microsoft.AspNetCore.Mvc;
using JordanInsider.Models;
using JordanInsider.Data;
using Microsoft.EntityFrameworkCore;

namespace JordanInsider.Controllers;

public class SmartTravelController : Controller
{
    private readonly ApplicationDbContext _context;

    public SmartTravelController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.ExchangeCount = await _context.CurrencyExchangeOffices.CountAsync();
        ViewBag.GroupTripCount = await _context.GroupTravelOpportunities.CountAsync(x => x.Status == "Open");
        ViewBag.RewardCount = await _context.RewardPointTransactions.SumAsync(x => (int?)x.Points) ?? 0;

        var model = new SmartTravelViewModel
        {
            GroupTrips = new List<GroupTripSuggestion>
            {
                new("Petra Culture Walk", "History, photography", "Petra", "Facebook opt-in group", 92),
                new("Wadi Rum Sunset Camp", "Adventure, camping", "Wadi Rum", "JordanInsider travelers", 88),
                new("Amman Food Trail", "Food, local culture", "Amman", "Instagram interests", 81)
            },
            ExchangeLocations = new List<ExchangeOfficeSuggestion>
            {
                new("Alawneh Exchange", "Downtown Amman", "1.8 km", "Open until 10:00 PM", 4.7m, "0.709 JOD/USD"),
                new("Airport Exchange Desk", "Queen Alia Airport", "4.2 km", "24 hours", 4.2m, "0.706 JOD/USD"),
                new("Western Union Partner", "Abdoun", "2.5 km", "Open until 8:00 PM", 4.5m, "0.708 JOD/USD")
            },
            RankingFactors = new List<string>
            {
                "Verified reviews only",
                "Real visit frequency",
                "Search and save behavior",
                "Time spent reading destination details",
                "Booking and event participation",
                "External tourism and safety data"
            }
        };

        return View(model);
    }
}
