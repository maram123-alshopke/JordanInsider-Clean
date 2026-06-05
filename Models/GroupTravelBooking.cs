namespace JordanInsider.Models;

public class GroupTravelBooking
{
    public int GroupTravelBookingId { get; set; }
    public int GroupTravelOpportunityId { get; set; }
    public string TravelerName { get; set; } = "";
    public string ContactInfo { get; set; } = "";
    public int SeatsRequested { get; set; } = 1;
    public bool ConsentToShareContact { get; set; }
    public string Status { get; set; } = "Requested";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? UserId { get; set; }
    public User? User { get; set; }
    public GroupTravelOpportunity? GroupTravelOpportunity { get; set; }
}