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
    public class JobPostRepository(ApplicationDbContext _context) : Repository<JobPost>(_context), IJobPostRepository
    {
        public override async Task<JobPost> GetById(Guid id)
        {
            return await _context.JobPosts
                .Include(j => j.CreatedBy)
                .Include(j => j.JobApplications)
                .FirstOrDefaultAsync(j => j.Id == id);
        }
    }
}
