using System;
using System.Collections.Generic;

namespace Vechai.Infrastructure.Persistence.Models;

public partial class price_quote
{
    public long id { get; set; }

    public short category_id { get; set; }

    public string? city { get; set; }

    public decimal? price_min_vnd { get; set; }

    public decimal? price_max_vnd { get; set; }

    public string unit { get; set; } = null!;

    public string? note { get; set; }

    public DateOnly effective_date { get; set; }

    public DateTime created_at { get; set; }

    public virtual category category { get; set; } = null!;
}
