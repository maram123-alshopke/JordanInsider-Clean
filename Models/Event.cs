using System;

namespace JordanInsider.Models
{
    public class Event
    {
        public int EventId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";     // Music/Culture/Food/Festival
        public string Location { get; set; } = "";
        public string? Venue { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public string? Price { get; set; }
        public string? ImageUrl { get; set; }
        public string? BookingUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<EventSubscription>? Subscriptions { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    }
}