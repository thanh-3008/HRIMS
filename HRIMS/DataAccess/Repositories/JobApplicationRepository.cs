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
    public class JobApplicationRepository(ApplicationDbContext _context) : Repository<JobApplication>(_context), IJobApplicationRepository
    {
        public override async Task<JobApplication> GetById(Guid id)
        {
            return await _context.JobApplications
                .Include(j => j.JobPost)
                .FirstOrDefaultAsync(j => j.Id == id);
        }
    }
}
