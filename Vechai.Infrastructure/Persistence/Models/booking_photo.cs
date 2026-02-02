using System;
using System.Collections.Generic;

namespace Vechai.Infrastructure.Persistence.Models;

public partial class booking_photo
{
    public long id { get; set; }

    public Guid booking_id { get; set; }

    public string url { get; set; } = null!;

    public short sort_order { get; set; }

    public DateTime created_at { get; set; }

    public virtual booking booking { get; set; } = null!;
}
