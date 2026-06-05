using JordanInsider.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JordanInsider.Controllers;

public class RewardsController : Controller
{
    private readonly ApplicationDbContext _context;

    public RewardsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userEmail = HttpContext.Session.GetString("UserEmail");
        var userName = HttpContext.Session.GetString("UserName");

        var transactions = await _context.RewardPointTransactions
            .AsNoTracking()
            .Where(x =>
                (!string.IsNullOrWhiteSpace(userEmail) && x.UserEmail == userEmail) ||
                (string.IsNullOrWhiteSpace(userEmail) && !string.IsNullOrWhiteSpace(userName) && x.UserName == userName))
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        ViewBag.TotalPoints = transactions.Sum(x => x.Points);

        var leaderboard = (await _context.RewardPointTransactions
            .AsNoTracking()
            .ToListAsync())
            .GroupBy(x => x.UserName)
            .Select(g => new RewardLeader(g.Key, g.Sum(x => x.Points)))
            .OrderByDescending(x => x.Points)
            .Take(10)
            .ToList();

        ViewBag.Leaderboard = leaderboard;

        return View(transactions);
    }
}

public record RewardLeader(string UserName, int Points);