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
    public class FeedbackRepository(ApplicationDbContext _context) : Repository<FeedBack>(_context), IFeedbackRepository
    {
        public override async Task<IEnumerable<FeedBack>> GetAll()
        {
            return await _context.FeedBacks.Include(n => n.CreatedBy).Where(n => !n.IsDeleted).ToListAsync();
        }

        public override async Task<FeedBack> GetById(Guid id)
        {
            return await _context.FeedBacks.Include(n => n.CreatedBy)
                .Include(n => n.Children.OrderBy(n => n.CreatedDate))
                .ThenInclude(n => n.CreatedBy)
                .FirstOrDefaultAsync(n => n.Id == id);
        }
    }
}
