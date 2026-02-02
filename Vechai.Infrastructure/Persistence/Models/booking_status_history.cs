using System;
using System.Collections.Generic;

namespace Vechai.Infrastructure.Persistence.Models;

public partial class booking_status_history
{
    public long id { get; set; }

    public Guid booking_id { get; set; }

    public Guid? changed_by { get; set; }

    public string? note { get; set; }

    public DateTime created_at { get; set; }

    public virtual booking booking { get; set; } = null!;

    public virtual user? changed_byNavigation { get; set; }
}
