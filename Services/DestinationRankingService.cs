using JordanInsider.Data;
using JordanInsider.Models;
using Microsoft.EntityFrameworkCore;

namespace JordanInsider.Services;

public class DestinationRankingService
{
    private readonly ApplicationDbContext _context;

    public DestinationRankingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<DestinationRankingItem>> GetTrustedRankingAsync()
    {
        var destinations = await _context.Destinations.AsNoTracking().ToListAsync();
        var comments = await _context.Comments
            .AsNoTracking()
            .Where(c => c.ModerationStatus == "Approved")
            .ToListAsync();

        return destinations
            .Select(destination =>
            {
                var destinationComments = comments
                    .Where(c => c.DestinationId == destination.DestinationId)
                    .ToList();

                var approvedCount = destinationComments.Count;
                var verifiedCount = destinationComments.Count(c => c.IsUserVerified);
                var averageTrust = destinationComments.Count == 0
                    ? 0
                    : destinationComments.Average(c => c.TrustScore);

                var behaviorScore = Math.Min(approvedCount * 6, 30);
                var verificationScore = Math.Min(verifiedCount * 10, 30);
                var trustScore = averageTrust * 0.30;
                var ratingScore = (double)destination.Rating * 8;

                var finalScore = Math.Round(behaviorScore + verificationScore + trustScore + ratingScore, 2);

                return new DestinationRankingItem
                {
                    DestinationId = destination.DestinationId,
                    Name = destination.Name,
                    Category = destination.Category,
                    ImageUrl = destination.ImageUrl,
                    OriginalRating = destination.Rating,
                    TrustworthyScore = Math.Min(finalScore, 100),
                    ApprovedComments = approvedCount,
                    VerifiedComments = verifiedCount,
                    AverageCommentTrust = Math.Round(averageTrust, 2),
                    MainReason = $"Uses {approvedCount} approved comments, {verifiedCount} verified comments, and average trust {Math.Round(averageTrust, 1)}."
                };
            })
            .OrderByDescending(x => x.TrustworthyScore)
            .ToList();
    }
}