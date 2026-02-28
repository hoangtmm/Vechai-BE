using System;

namespace Vechai.Infrastructure.Persistence.Models;

public partial class refresh_token
{
    public Guid id { get; set; }

    public Guid user_id { get; set; }

    public string token { get; set; } = null!;

    public DateTime expires_at { get; set; }

    public DateTime created_at { get; set; }

    public bool is_revoked { get; set; }

    public virtual user user { get; set; } = null!;
}
