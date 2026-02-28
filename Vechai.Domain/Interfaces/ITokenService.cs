using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vechai.Domain.Entities;

namespace Vechai.Domain.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        Task<bool> ValidateRefreshTokenAsync(string token, Guid userId);
        Task StoreRefreshTokenAsync(Guid userId, string token);
        Task RevokeRefreshTokenAsync(string token);
    }
}