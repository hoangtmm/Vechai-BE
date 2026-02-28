using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vechai.Domain.Entities;
namespace Vechai.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?>GetByUserNameAsync(string username); 
        Task<User?> GetByIdAsync(Guid id);
        Task<User> CreateAsync(User user);
        Task UpdateAsync(User user);
    }
}