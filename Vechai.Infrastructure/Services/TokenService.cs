using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Vechai.Domain.Entities;
using Vechai.Domain.Interfaces;
using Vechai.Infrastructure.Persistence;
using Vechai.Infrastructure.Persistence.Models;

namespace Vechai.Infrastructure.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _context;

    public TokenService(IConfiguration configuration, AppDbContext context)
    {
        _configuration = configuration;
        _context = context;
    }

    public string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.UserName)
        };

        var jwtKey = _configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey))
        {
            throw new InvalidOperationException("Jwt:Key is not configured.");
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public async Task StoreRefreshTokenAsync(Guid userId, string token)
    {
        var refreshToken = new refresh_token
        {
            id = Guid.NewGuid(),
            user_id = userId,
            token = token,
            expires_at = DateTime.UtcNow.AddDays(7),
            created_at = DateTime.UtcNow,
            is_revoked = false
        };

        _context.refresh_tokens.Add(refreshToken);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ValidateRefreshTokenAsync(string token, Guid userId)
    {
        var refreshToken = await _context.refresh_tokens
            .FirstOrDefaultAsync(rt => rt.token == token && rt.user_id == userId);

        return refreshToken != null
               && refreshToken.expires_at > DateTime.UtcNow
               && !refreshToken.is_revoked;
    }

    public async Task RevokeRefreshTokenAsync(string token)
    {
        var refreshToken = await _context.refresh_tokens
            .FirstOrDefaultAsync(rt => rt.token == token);

        if (refreshToken != null)
        {
            refreshToken.is_revoked = true;
            await _context.SaveChangesAsync();
        }
    }
}
