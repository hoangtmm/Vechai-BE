using System;
using System.Collections.Generic;

namespace Vechai.Infrastructure.Persistence.Models;

public partial class user_identity
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public string? provider_subject { get; set; }

    public string? email { get; set; }

    public string? phone { get; set; }

    public string? password_hash { get; set; }

    public string? password_algo { get; set; }

    public bool is_primary { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual user user { get; set; } = null!;
}
