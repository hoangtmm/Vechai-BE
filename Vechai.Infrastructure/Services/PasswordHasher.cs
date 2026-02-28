using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vechai.Application.Interfaces;
using Vechai.Application.DTOs.Auth;
using System.Threading.Channels;

namespace Vechai.Infrastructure.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);    
        }
        public bool VerifyPassword(string hashedPassword, string providedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(providedPassword, hashedPassword);
        }
    }
    
}