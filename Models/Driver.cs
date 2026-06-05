using System;
using System.Collections.Generic;

namespace JordanInsider.Models;

public partial class Driver
{
    public int DriverId { get; set; }

    public string? FullName { get; set; }

    public string? Location { get; set; }

    public string? Languages { get; set; }

    public string? Bio { get; set; }

    public decimal? Rating { get; set; }

    public string? ImageUrl { get; set; }

    public string? CarType { get; set; }

    public bool IsVerified { get; set; }
    public decimal? TripPrice { get; set; }
    public DateTime? CreatedAt { get; set; }
    public decimal? StartingTripPrice { get; set; }

    public virtual ICollection<BookingRequests> BookingRequests { get; set; } = new List<BookingRequests>();
}