using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EduAdminSystem.Data;
using EduAdminSystem.Models;

namespace EduAdminSystem.Repositories
{
    public class GradeRepository
    {
        private readonly AppDbContext _context;

        public GradeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Grade>> GetAllAsync()
        {
            return await _context.Grades.Include(g => g.Student).Include(g => g.Schedule).ToListAsync();
        }
    }
}