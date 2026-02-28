using System;
using System.Collections.Generic;

namespace Vechai.Infrastructure.Persistence.Models;

public partial class listing
{
    public Guid id { get; set; }

    public string public_code { get; set; } = null!;

    public Guid seller_id { get; set; }

    public short category_id { get; set; }

    public string title { get; set; } = null!;

    public string? description { get; set; }

    public decimal? estimated_weight_kg { get; set; }

    public decimal? desired_price_vnd { get; set; }

    public string? city { get; set; }

    public string? district { get; set; }

    public string? ward { get; set; }

    public string address_text { get; set; } = null!;

    public decimal? latitude { get; set; }

    public decimal? longitude { get; set; }

    public DateTime? available_from { get; set; }

    public DateTime? available_to { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public string status { get; set; } = null!;

    public virtual category category { get; set; } = null!;

    public virtual ICollection<listing_photo> listing_photos { get; set; } = new List<listing_photo>();

    public virtual ICollection<offer> offers { get; set; } = new List<offer>();

    public virtual user seller { get; set; } = null!;
}
