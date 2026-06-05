namespace JordanInsider.Models
{
    public class CommentSecurity
    {
        public int Id { get; set; }
        public int CommentId { get; set; }
        public bool IsSpam { get; set; }
        public bool ContainsAbuse { get; set; }
        public bool IsVerifiedUser { get; set; }
        public int TrustScore { get; set; }
        public int ReportsCount { get; set; }
        public string ModerationStatus { get; set; } = "Pending";
    }
}