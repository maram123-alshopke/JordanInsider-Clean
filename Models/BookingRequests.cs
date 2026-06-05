using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace JordanInsider.Models;

public partial class BookingRequests
{
    public int BookingRequestId { get; set; }

    public int DriverId { get; set; }

    public string CustomerName { get; set; } = null!;

    public DateOnly TripDate { get; set; }

    public int Passengers { get; set; }

    public string PickupLocation { get; set; } = null!;

    public string ContactInfo { get; set; } = null!;

    public string? Notes { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public decimal TripPrice { get; set; }  // Default value to avoid null issues

    public decimal PlatformCommission { get; set; }  // Default value to avoid null issues

    public decimal DepositAmount { get; set; }

    public string DepositStatus { get; set; } = "Unpaid";

    public string? PaymentReference { get; set; }

    public string CancellationPolicy { get; set; } = "Full deposit refund up to 24 hours before the trip. No refund for late cancellation.";

    public string RefundStatus { get; set; } = "NotRequested";

    public DateTime? CancelledAt { get; set; }

    [ValidateNever]
    public virtual Driver Driver { get; set; } = null!;
    //public int? UserId { get; set; }
    //public User? User { get; set; }
}