using System.Security.Cryptography;
using System.Text;
using JordanInsider.Models;

namespace JordanInsider.Services;

public class CommentModerationService
{
    private readonly GeminiChatService _ai;

    public CommentModerationService(GeminiChatService ai)
    {
        _ai = ai;
    }

    public async Task<Comment> ModeratedCommentAsync(int? eventId, int? destinationId, string userName, string text, string? imagePath, bool isVerified, string? ipAddress)
    {
        var result = await _ai.ModerateCommentAsync(text, isVerified);

        return new Comment
        {
            EventId = eventId,
            DestinationId = destinationId,
            UserName = userName.Trim(),
            Text = text.Trim(),
            ImageUrl = imagePath,
            CreatedAt = DateTime.Now,
            IsUserVerified = isVerified,
            ModerationStatus = result.Status,
            ModerationReason = result.Reason,
            TrustScore = result.TrustScore,
            RewardPoints = result.Status == "Approved" ? (isVerified ? 10 : 5) : 0,
            SourceIpHash = HashIp(ipAddress)
        };
    }

    private static string? HashIp(string? ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            return null;

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(ipAddress));
        return Convert.ToHexString(bytes);
    }
}