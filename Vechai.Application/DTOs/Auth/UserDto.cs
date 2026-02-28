using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Vechai.Application.DTOs.Auth
{
public record UserDto(
    Guid Id,
    string Email,
    string Username,
    DateTime CreatedAt
);
}