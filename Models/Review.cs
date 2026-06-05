using System;
using System.Collections.Generic;

namespace JordanInsider.Models;

public partial class Review
{
    public int ReviewId { get; set; }

    public int? UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string LocationName { get; set; } = null!;

    public string ReviewText { get; set; } = null!;

    public int Rating { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsRecommended { get; set; }

    public DateOnly ReviewDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? User { get; set; }
}
