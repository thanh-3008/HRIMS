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
    public class AttendanceRepository(ApplicationDbContext _context) : Repository<Attendance>(_context), IAttendanceRepository
    {
        public async Task<IEnumerable<Attendance>> GetByUserID(Guid userID)
        {
            return await _context.Attendances
                .Include(x => x.Employee)
                .ThenInclude(x => x.User)
                .Where(x => x.Employee.UserID == userID && !x.IsDeleted)
                .ToListAsync();
        }

        public override async Task<IEnumerable<Attendance>> GetAll()
        {
            return await _context.Attendances
                .Include(x => x.Employee)
                .ThenInclude(x => x.User)
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }
        public override async Task<Attendance> GetById(Guid id)
        {
            return await _context.Attendances
                .Include(x => x.Employee)
                .ThenInclude(x => x.User)
                .FirstOrDefaultAsync(x => x.ID == id);
        }
    }
}
