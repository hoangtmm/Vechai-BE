using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vechai.Domain.Interfaces;
using Vechai.Application.Interfaces;
using Vechai.Application.Common;
using Vechai.Application.DTOs.Auth;
using Vechai.Domain.Entities;
namespace Vechai.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly ITokenService _tokenService;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        public AuthService(ITokenService tokenService, IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _tokenService = tokenService;
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }
        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
        {
            // Find email or username
            var user = await FindUserAsync(request.EmailOrUsername);
            if (user == null)
                return Result<LoginResponse>.Failure("Invalid credentials");
            // Verify password
            if (!_passwordHasher.VerifyPassword(user.PasswordHash, request.Password))
                return Result<LoginResponse>.Failure("Invalid credentials");
            if (!user.IsActive)
                return Result<LoginResponse>.Failure("Account is inactive");
            // Generate tokens
            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            // Store refresh token
            await _tokenService.StoreRefreshTokenAsync(user.Id, refreshToken);

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            // Map to response
            var response = new LoginResponse(
                AccessToken: accessToken,
                RefreshToken: refreshToken,
                User: new UserDto(user.Id, user.Email, user.UserName, user.CreatedAt)
            );
            return Result<LoginResponse>.Success(response);
        }
        public async Task<User?> FindUserAsync(string emailOrUsername)
        {
            if (emailOrUsername.Contains("@"))
                return await _userRepository.GetByEmailAsync(emailOrUsername);
            return await _userRepository.GetByUserNameAsync(emailOrUsername);
        }

    }

}