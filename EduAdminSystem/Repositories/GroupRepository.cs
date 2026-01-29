using EduAdminSystem.Data;
using EduAdminSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduAdminSystem.Repositories
{
    public class GroupRepository
    {
        private readonly AppDbContext _context;
        
        public GroupRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Group>> GetAllAsync()
        {
            return await _context.Groups
                .Include(g => g.Teacher)
                .Include(g => g.Students)
                .ToListAsync();
        }

        public async Task<Group?> GetByIdAsync(int id)
        {
            return await _context.Groups
                .Include(g => g.Teacher)
                .Include(g => g.Students)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task AddAsync(Group group)
        {
            _context.Groups.Add(group);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Group group)
        {
            _context.Groups.Update(group);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var group = await _context.Groups.FindAsync(id);
            if (group != null)
            {
                _context.Groups.Remove(group);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Groups.AnyAsync(g => g.Id == id);
        }

        public async Task<List<Group>> GetGroupsByTeacherIdAsync(int teacherId)
        {
            return await _context.Groups
                .Where(g => g.TeacherId == teacherId)
                .Include(g => g.Teacher)
                .Include(g => g.Students)
                .ToListAsync();
        }
    }
}