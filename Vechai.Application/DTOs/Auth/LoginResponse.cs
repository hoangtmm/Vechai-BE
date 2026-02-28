using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Vechai.Application.DTOs.Auth
{
    public record LoginResponse
    (
         string AccessToken,
        string RefreshToken,
        UserDto User 
    );
}