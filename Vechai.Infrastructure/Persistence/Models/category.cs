using System;
using System.Collections.Generic;

namespace Vechai.Infrastructure.Persistence.Models;

public partial class category
{
    public short id { get; set; }

    public string name { get; set; } = null!;

    public bool is_active { get; set; }

    public short sort_order { get; set; }

    public DateTime created_at { get; set; }

    public virtual ICollection<booking> bookings { get; set; } = new List<booking>();

    public virtual ICollection<listing> listings { get; set; } = new List<listing>();

    public virtual ICollection<price_quote> price_quotes { get; set; } = new List<price_quote>();
}
