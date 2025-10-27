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
    public class LeaveRequestRepository(ApplicationDbContext context) : Repository<LeaveRequest>(context), ILeaveRequestRepository
    {
        public async Task<IEnumerable<LeaveRequest>> GetLeaveRequestsByUserID(Guid userId)
        {
            return await context.LeaveRequests
                .Include(x => x.Employee)
                .ThenInclude(x => x.User)
                .ThenInclude(x => x.Departments)
                .Where(x => x.Employee.UserID == userId)
                .OrderBy(x => x.StartDate)
                .ToListAsync();
        }

        public override async Task<IEnumerable<LeaveRequest>> GetAll()
        {
            return await context.LeaveRequests
                .Include(x => x.Employee)
                .ThenInclude(x => x.User)
                .ThenInclude(x => x.Departments)
                .ToListAsync();
        }
    }
}
