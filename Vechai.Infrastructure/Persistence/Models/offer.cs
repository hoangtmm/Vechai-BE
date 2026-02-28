using System;
using System.Collections.Generic;

namespace Vechai.Infrastructure.Persistence.Models;

public partial class offer
{
    public Guid id { get; set; }

    public Guid listing_id { get; set; }

    public Guid collector_id { get; set; }

    public decimal price_vnd { get; set; }

    public DateTime pickup_time { get; set; }

    public string? note { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public string status { get; set; } = null!;

    public virtual user collector { get; set; } = null!;

    public virtual listing listing { get; set; } = null!;
}
