using System;
using System.Collections.Generic;

namespace Vechai.Infrastructure.Persistence.Models;

public partial class booking
{
    public Guid id { get; set; }

    public string public_code { get; set; } = null!;

    public Guid? customer_user_id { get; set; }

    public string customer_name { get; set; } = null!;

    public string customer_phone { get; set; } = null!;

    public short category_id { get; set; }

    public string? note { get; set; }

    public decimal? estimated_weight_kg { get; set; }

    public string? city { get; set; }

    public string? district { get; set; }

    public string? ward { get; set; }

    public string address_text { get; set; } = null!;

    public decimal? latitude { get; set; }

    public decimal? longitude { get; set; }

    public DateTime? requested_from { get; set; }

    public DateTime? requested_to { get; set; }

    public Guid? assigned_collector_id { get; set; }

    public decimal? final_weight_kg { get; set; }

    public decimal? final_price_vnd { get; set; }

    public string? staff_note { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual user? assigned_collector { get; set; }

    public virtual ICollection<booking_photo> booking_photos { get; set; } = new List<booking_photo>();

    public virtual ICollection<booking_status_history> booking_status_histories { get; set; } = new List<booking_status_history>();

    public virtual category category { get; set; } = null!;

    public virtual user? customer_user { get; set; }
}
