namespace JordanInsider.Models;

public class DestinationRankingItem
{
    public int DestinationId { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string? ImageUrl { get; set; }
    public decimal OriginalRating { get; set; }
    public double TrustworthyScore { get; set; }
    public int ApprovedComments { get; set; }
    public int VerifiedComments { get; set; }
    public double AverageCommentTrust { get; set; }
    public string MainReason { get; set; } = "";
}