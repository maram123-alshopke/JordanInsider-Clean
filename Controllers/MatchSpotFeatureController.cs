using Microsoft.AspNetCore.Mvc;
using JordanInsider.Data;
using JordanInsider.Models;

namespace JordanInsider.Controllers
{
    public class MatchSpotFeaturesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MatchSpotFeaturesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: /MatchSpotFeatures/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int matchSpotId, string featureText)
        {
            if (matchSpotId <= 0 || string.IsNullOrWhiteSpace(featureText))
                return RedirectToAction("Details", "MatchSpots", new { id = matchSpotId });

            var feature = new MatchSpotFeature
            {
                MatchSpotId = matchSpotId,
                FeatureText = featureText.Trim()
            };

            _context.MatchSpotFeatures.Add(feature);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "MatchSpots", new { id = matchSpotId });
        }

        // POST: /MatchSpotFeatures/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var feature = await _context.MatchSpotFeatures.FindAsync(id);
            if (feature == null) return NotFound();

            int matchSpotId = feature.MatchSpotId;

            _context.MatchSpotFeatures.Remove(feature);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "MatchSpots", new { id = matchSpotId });
        }
    }
}
