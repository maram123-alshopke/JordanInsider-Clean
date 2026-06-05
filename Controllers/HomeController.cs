using JordanInsider.Data;
using JordanInsider.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace JordanInsider.Controllers
{
    public class HomeController : Controller
    {

       
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.DestinationsCount = await _context.Destinations.CountAsync();
            ViewBag.DriversCount = await _context.Drivers.CountAsync();
            ViewBag.EventsCount = await _context.Events.CountAsync();
            ViewBag.ReviewsCount = await _context.Reviews.CountAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
