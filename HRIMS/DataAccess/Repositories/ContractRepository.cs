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
    public class ContractRepository(ApplicationDbContext _context) : Repository<Contract>(_context), IContractRepository
    {
        public override async Task<IEnumerable<Contract>> GetAll()
        {
            return await _context.Contracts
                .Include(x => x.Employee)
                .ThenInclude(x => x.User)
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public override async Task<Contract> GetById(Guid id)
        {
            return await _context.Contracts
                .Include(x => x.Employee)
                .ThenInclude(x => x.User)
                .FirstOrDefaultAsync(x => x.ID == id);
        }
    }
}
