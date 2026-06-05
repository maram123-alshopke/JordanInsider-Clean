using System;

namespace JordanInsider.Models
{
    public class EventSubscription   // 👈 مهم جدًا
    {
        public int Id { get; set; }

        public string Email { get; set; } = "";

        public int EventId { get; set; }
        public Event Event { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }

        public DateTime SubscribedAt { get; set; } = DateTime.Now;
    }
}