using System;
using System.Collections.Generic;

namespace JordanInsider.Models;

public partial class Destination
{
    public int DestinationId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public string Category { get; set; } = null!;

    public decimal Rating { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}