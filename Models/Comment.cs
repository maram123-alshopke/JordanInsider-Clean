using System;

namespace JordanInsider.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public string? UserName { get; set; }
        public string? Text { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? DestinationId { get; set; }
        public string? ImageUrl { get; set; }
        public int? EventId { get; set; }
        public bool IsUserVerified { get; set; }
        public string ModerationStatus { get; set; } = "Pending";
        public string? ModerationReason { get; set; }
        public int TrustScore { get; set; }
        public int HelpfulVotes { get; set; }
        public int ReportCount { get; set; }
        public int RewardPoints { get; set; }
        public string? SourceIpHash { get; set; }
        public Destination? Destination { get; set; }
        public Event? Event { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public ICollection<RewardPointTransaction> RewardPointTransactions { get; set; } = new List<RewardPointTransaction>();
    }
}