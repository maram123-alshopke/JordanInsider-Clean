using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace JordanInsider.Models;

public partial class MatchSpotFeature
{
    public int MatchSpotFeatureId { get; set; }

    public int MatchSpotId { get; set; }

    public string FeatureText { get; set; } = null!;

    [ValidateNever]
    public virtual MatchSpot MatchSpot { get; set; } = null!;
}
