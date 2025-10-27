using BusinessObject.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Interfaces
{
    public interface IAttendanceRepository : IRepository<Attendance>    
    {
        Task<IEnumerable<Attendance>> GetByUserID(Guid userID); 
    }
}
