using EduAdminSystem.Data;
using EduAdminSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduAdminSystem.Repositories
{
    public class UserRepository
    {
        private readonly AppDbContextFactory _contextFactory;

        public UserRepository(AppDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<User?> GetByLoginAsync(string login)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Users
                .AsNoTracking() 
                .FirstOrDefaultAsync(u => u.Login == login);
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> CreateUserAsync(User user)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Users.Add(user);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Users.Update(user);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Users.FindAsync(id);
            if (user != null)
            {
                context.Users.Remove(user);
                return await context.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<bool> LoginExistsAsync(string login)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Users
                .AnyAsync(u => u.Login == login);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Users
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .ToListAsync();
        }

        public async Task<List<User>> GetUsersByRoleAsync(string role)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Users
                .AsNoTracking()
                .Where(u => u.Role == role)
                .ToListAsync();
        }
    }
}