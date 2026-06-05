using System;
using System.Collections.Generic;

namespace JordanInsider.Models
{
    public partial class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        //public ICollection<BookingRequests> BookingRequests { get; set; } = new List<BookingRequests>();
        public ICollection<GroupTravelBooking> GroupTravelBookings { get; set; } = new List<GroupTravelBooking>();
        public ICollection<RewardPointTransaction> RewardPointTransactions { get; set; } = new List<RewardPointTransaction>();
        public ICollection<EventSubscription> EventSubscriptions { get; set; } = new List<EventSubscription>();

        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
