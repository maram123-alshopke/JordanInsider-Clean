using JordanInsider.Data;
using JordanInsider.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JordanInsider.Controllers;

public class CurrencyExchangeController : Controller
{
    private readonly ApplicationDbContext _context;

    public CurrencyExchangeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(double? lat, double? lng)
    {
        var offices = await _context.CurrencyExchangeOffices
            .AsNoTracking()
            .ToListAsync();

        var userLat = lat ?? 31.9539;
        var userLng = lng ?? 35.9106;

        var ranked = offices
            .Select(office => new CurrencyExchangeSuggestion(office, DistanceKm(userLat, userLng, office.Latitude, office.Longitude)))
            .OrderBy(x => x.DistanceKm)
            .ThenByDescending(x => x.Office.ExchangeRate)
            .ThenByDescending(x => x.Office.ReliabilityScore)
            .ThenByDescending(x => x.Office.Rating)
            .ToList();

        ViewBag.UserLat = userLat;
        ViewBag.UserLng = userLng;

        return View(ranked);
    }

    private static double DistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double radius = 6371;
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);
        var a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
            Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        return Math.Round(radius * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a)), 2);
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;
}

public record CurrencyExchangeSuggestion(CurrencyExchangeOffice Office, double DistanceKm);
