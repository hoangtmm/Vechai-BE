using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vechai.Domain.Entities;
using Vechai.Domain.Interfaces;
using Vechai.Infrastructure.Persistence;
using Vechai.Infrastructure.Persistence.Models;

namespace Vechai.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var identity = await _context.user_identities
                .Include(i => i.user)
                .FirstOrDefaultAsync(i => i.email == email);

            if (identity == null)
            {
                return null;
            }

            return ToDomain(identity.user, identity);
        }

        public async Task<User?> GetByUserNameAsync(string username)
        {
            var dbUser = await _context.users
                .Include(u => u.user_identities)
                .FirstOrDefaultAsync(u => u.full_name == username);

            if (dbUser == null)
            {
                return null;
            }

            var primaryIdentity = dbUser.user_identities.FirstOrDefault(i => i.is_primary);
            return ToDomain(dbUser, primaryIdentity);
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            var dbUser = await _context.users
                .Include(u => u.user_identities)
                .FirstOrDefaultAsync(u => u.id == id);

            if (dbUser == null)
            {
                return null;
            }

            var primaryIdentity = dbUser.user_identities.FirstOrDefault(i => i.is_primary);
            return ToDomain(dbUser, primaryIdentity);
        }

        public async Task<User> CreateAsync(User user)
        {
            var dbUser = new user
            {
                id = user.Id == Guid.Empty ? Guid.NewGuid() : user.Id,
                full_name = user.UserName,
                is_active = user.IsActive,
                last_login_at = user.LastLoginAt,
                created_at = user.CreatedAt == default ? DateTime.UtcNow : user.CreatedAt,
                updated_at = DateTime.UtcNow
            };

            var dbIdentity = new user_identity
            {
                id = Guid.NewGuid(),
                user_id = dbUser.id,
                email = user.Email,
                password_hash = user.PasswordHash,
                is_primary = true,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            };

            _context.users.Add(dbUser);
            _context.user_identities.Add(dbIdentity);
            await _context.SaveChangesAsync();

            return ToDomain(dbUser, dbIdentity);
        }

        public async Task UpdateAsync(User user)
        {
            var dbUser = await _context.users
                .Include(u => u.user_identities)
                .FirstOrDefaultAsync(u => u.id == user.Id);

            if (dbUser == null)
            {
                return;
            }

            dbUser.full_name = user.UserName;
            dbUser.is_active = user.IsActive;
            dbUser.last_login_at = user.LastLoginAt;
            dbUser.updated_at = DateTime.UtcNow;

            var primaryIdentity = dbUser.user_identities.FirstOrDefault(i => i.is_primary);
            if (primaryIdentity == null)
            {
                primaryIdentity = new user_identity
                {
                    id = Guid.NewGuid(),
                    user_id = dbUser.id,
                    is_primary = true,
                    created_at = DateTime.UtcNow
                };
                _context.user_identities.Add(primaryIdentity);
            }

            primaryIdentity.email = user.Email;
            primaryIdentity.password_hash = user.PasswordHash;
            primaryIdentity.updated_at = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        private static User ToDomain(user dbUser, user_identity? primaryIdentity)
        {
            return new User
            {
                Id = dbUser.id,
                Email = primaryIdentity?.email ?? string.Empty,
                UserName = dbUser.full_name,
                PasswordHash = primaryIdentity?.password_hash ?? string.Empty,
                CreatedAt = dbUser.created_at,
                LastLoginAt = dbUser.last_login_at,
                IsActive = dbUser.is_active
            };
        }
    }
}
