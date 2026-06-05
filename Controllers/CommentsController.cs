using JordanInsider.Data;
using JordanInsider.Models;
using JordanInsider.Services;
using Microsoft.AspNetCore.Mvc;

public class CommentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CommentModerationService _moderationService;

    public CommentsController(ApplicationDbContext context, CommentModerationService moderationService)
    {
        _context = context;
        _moderationService = moderationService;
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Add(
        int? eventId,
        int? destinationId,
        string userName,
        string text,
        string? imageUrl,
        IFormFile? imageFile)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(text))
            return BadRequest("Please enter your name and comment.");

        if (text.Length > 1200)
            return BadRequest("Comment is too long.");

        var finalImagePath = await SaveCommentImage(imageFile, imageUrl);
        var isVerified = !string.IsNullOrWhiteSpace(HttpContext.Session.GetString("UserEmail"));

        var comment = await _moderationService.ModeratedCommentAsync(
            eventId,
            destinationId,
            userName,
        text,
        finalImagePath,
        isVerified,
        HttpContext.Connection.RemoteIpAddress?.ToString());
        comment.UserId = HttpContext.Session.GetInt32("UserId");

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        if (comment.RewardPoints > 0)
        {
            _context.RewardPointTransactions.Add(new RewardPointTransaction
            {
                UserId = HttpContext.Session.GetInt32("UserId"),
                UserEmail = HttpContext.Session.GetString("UserEmail"),
                UserName = comment.UserName ?? userName.Trim(),
                Points = comment.RewardPoints,
                Reason = comment.IsUserVerified
                    ? "Approved verified travel comment"
                    : "Approved guest travel comment",
                CommentId = comment.Id,
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }

        return Ok(new
        {
            status = comment.ModerationStatus,
            reason = comment.ModerationReason,
            trustScore = comment.TrustScore,
            rewardPoints = comment.RewardPoints
        });
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Report(int id, string? reason)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
            return NotFound();

        comment.ReportCount += 1;

        if (comment.ReportCount >= 3)
        {
            comment.ModerationStatus = "Pending";
            comment.ModerationReason = string.IsNullOrWhiteSpace(reason)
                ? "Reported by travelers"
                : "Reported: " + reason.Trim();
        }

        await _context.SaveChangesAsync();
        return Redirect(Request.Headers.Referer.ToString() ?? "/Destinations");
    }

    private async Task<string?> SaveCommentImage(IFormFile? imageFile, string? imageUrl)
    {
        if (imageFile != null && imageFile.Length > 0)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return null;

            var fileName = Guid.NewGuid() + extension;
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return "/img/" + fileName;
        }

        return FixImageUrl(imageUrl);
    }

    private string? FixImageUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null;

        url = url.Trim();

        if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            url = "https://" + url;

        if (url.Contains("unsplash.com") && !url.Contains("?"))
            url += "?auto=format&fit=crop&w=800";

        return url;
    }
}