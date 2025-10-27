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
    public class NotificationRepository(ApplicationDbContext _context) : Repository<Notification>(_context), INotificationRepository
    {
        public override async Task<IEnumerable<Notification>> GetAll()
        {
            return await _context.Notifications.Include(n => n.CreatedBy).Where(n => !n.IsDeleted).ToListAsync();
        }

        public override async Task<Notification> GetById(Guid id)
        {
            return await _context.Notifications.Include(n => n.CreatedBy).FirstOrDefaultAsync(n => n.Id == id);
        }
    }
}
