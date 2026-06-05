using JordanInsider.Services;
using Microsoft.AspNetCore.Mvc;


namespace JordanInsider.Controllers;

public class TrustedRankingController : Controller
{
    private readonly DestinationRankingService _rankingService;

    public TrustedRankingController(DestinationRankingService rankingService)
    {
        _rankingService = rankingService;
    }

    public async Task<IActionResult> Index()
    {
        var ranking = await _rankingService.GetTrustedRankingAsync();
        return View(ranking);
    }
}