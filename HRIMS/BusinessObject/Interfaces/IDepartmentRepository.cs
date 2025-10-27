using BusinessObject.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Interfaces
{
    public interface IDepartmentRepository : IRepository<Department>
    {
        Task<Department> GetMyDepartmentAsync(Guid userId);
    }
}
