using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Vechai.Application.DTOs.Auth
{
    public record LoginRequest
    {
        public string EmailOrUsername { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }
}