namespace JordanInsider.Models;

public class RewardPointTransaction
{
    public int RewardPointTransactionId { get; set; }
    public string? UserEmail { get; set; }
    public string UserName { get; set; } = "";
    public int Points { get; set; }
    public string Reason { get; set; } = "";
    public int? CommentId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Comment? Comment { get; set; }
    public int? UserId { get; set; }
    public User? User { get; set; }
}