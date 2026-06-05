namespace JordanInsider.Models;

public class GroupTravelOpportunity
{
    public int GroupTravelOpportunityId { get; set; }
    public string Title { get; set; } = "";
    public string DestinationName { get; set; } = "";
    public string Interests { get; set; } = "";
    public string Languages { get; set; } = "English";
    public DateTime TripDate { get; set; }
    public int AvailableSeats { get; set; }
    public decimal PricePerPerson { get; set; }
    public string OrganizerName { get; set; } = "";
    public string ContactInfo { get; set; } = "";
    public string SourcePlatform { get; set; } = "";
    public string SourceName { get; set; } = "";
    public string SourceUrl { get; set; } = "";
    public bool RequiresConsentToShareContact { get; set; } = true;
    public string PrivacyNote { get; set; } = "We share your contact with the organizer only after you agree.";
    public string Status { get; set; } = "Open";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? ImageUrl { get; set; }
    public ICollection<GroupTravelBooking> Bookings { get; set; } = new List<GroupTravelBooking>();
}