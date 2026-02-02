using System;
using System.Collections.Generic;

namespace Vechai.Infrastructure.Persistence.Models;

public partial class user
{
    public Guid id { get; set; }

    public string full_name { get; set; } = null!;

    public bool is_active { get; set; }

    public DateTime? last_login_at { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<booking_status_history> booking_status_histories { get; set; } = new List<booking_status_history>();

    public virtual ICollection<booking> bookingassigned_collectors { get; set; } = new List<booking>();

    public virtual ICollection<booking> bookingcustomer_users { get; set; } = new List<booking>();

    public virtual ICollection<listing> listings { get; set; } = new List<listing>();

    public virtual ICollection<offer> offers { get; set; } = new List<offer>();

    public virtual ICollection<user_identity> user_identities { get; set; } = new List<user_identity>();
}
