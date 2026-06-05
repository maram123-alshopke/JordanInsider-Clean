using System;
using System.Collections.Generic;

namespace JordanInsider.Models;

public partial class MatchSpot
{
    public int MatchSpotId { get; set; }

    public string Name { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Location { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public decimal Rating { get; set; }

    public bool HasBooking { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<MatchSpotFeature> MatchSpotFeatures { get; set; } = new List<MatchSpotFeature>();
}
