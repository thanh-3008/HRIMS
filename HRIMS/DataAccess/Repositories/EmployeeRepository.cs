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
    public class EmployeeRepository(ApplicationDbContext _context) : Repository<Employee>(_context), IEmployeeRepository
    {
        public override async Task<IEnumerable<Employee>> GetAll()
        {
            return await _context.Employees
                .Include(x => x.User)
                .ToListAsync();
        }
    }
}
