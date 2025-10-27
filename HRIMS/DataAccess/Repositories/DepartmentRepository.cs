using BusinessObject.Entities;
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
    public class DepartmentRepository(ApplicationDbContext context) : Repository<Department>(context), IDepartmentRepository
    {
        public override async Task<IEnumerable<Department>> GetAll()
        {
            return await context.Departments
                .Include(d => d.Manager)
                .Where(d => !d.IsDeleted)
                .ToListAsync();
        }

        public override async Task<Department> GetById(Guid id)
        {
            return await context.Departments
                .Include(d => d.Manager)
                .Include(d => d.Employees)
                .ThenInclude(e => e.User)
                .FirstOrDefaultAsync(d => d.ID == id);
        }
        public async Task<Department> GetMyDepartmentAsync(Guid userId)
        {
            return await context.Departments
                .Include(d => d.Manager)
                .Include(d => d.Employees)
                    .ThenInclude(e => e.User)
                .Where(d => d.Employees.Any(e => e.UserID == userId) && !d.IsDeleted)
                .FirstOrDefaultAsync();
        }

    }
}
