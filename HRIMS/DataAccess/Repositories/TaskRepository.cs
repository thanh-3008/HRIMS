using BusinessObject.Interfaces;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class TaskRepository(ApplicationDbContext _context) : Repository<BusinessObject.Entities.Task>(_context), ITaskRepository
    {
        public override async Task<IEnumerable<BusinessObject.Entities.Task>> GetAll()
        {
            return await _context.Tasks
                .Include(t => t.Employee)
                .ThenInclude(e => e.User)
                .Include(t => t.Department)
                .Where(t => !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public override async Task<BusinessObject.Entities.Task> GetById(Guid id)
        {
            return await _context.Tasks
                .Include(t => t.Employee)
                .Include(t => t.Department)
                .FirstOrDefaultAsync(t => t.ID == id);
        }
    }
}
