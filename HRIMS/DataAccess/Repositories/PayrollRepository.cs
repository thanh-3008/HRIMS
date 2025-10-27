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
    public class PayrollRepository(ApplicationDbContext _context) : Repository<Payroll>(_context), IPayrollRepository
    {
        public async Task<decimal?> GetLatestSalary(Guid employeeId)
        {
            var latestContract = await _context.Contracts
                .Where(c => c.EmployeeID == employeeId && !c.IsDeleted)
                .OrderByDescending(c => c.StartDate)
                .FirstOrDefaultAsync();

            return latestContract?.Salary;
        }

        public override async Task<IEnumerable<Payroll>> GetAll()
        {
            return await _context.Payrolls
                .Include(x => x.Employee)
                .ThenInclude(x => x.User)
                .Include(x => x.Employee)
                .ThenInclude(x => x.Department)
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public override async Task<Payroll> GetById(Guid id)
        {
            return await _context.Payrolls
                .Include(x => x.Employee)
                .ThenInclude(x => x.User)
                .Include(x => x.Employee)
                .ThenInclude(x => x.Department)
                .FirstOrDefaultAsync(x => x.ID == id);
        }
    }
}
