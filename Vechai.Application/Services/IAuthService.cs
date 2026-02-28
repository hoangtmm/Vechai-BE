using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vechai.Application.Common;
using Vechai.Application.DTOs.Auth;
namespace Vechai.Application.Services
{
    public interface IAuthService
    {
        Task<Result<LoginResponse>> LoginAsync(LoginRequest request);
    }
}