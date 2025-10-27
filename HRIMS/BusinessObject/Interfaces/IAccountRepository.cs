using BusinessObject.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Interfaces
{
    public interface IAccountRepository : IRepository<User>
    {
        Task<User?> Authenticate(string email, string password);
        Task<bool> IsEmailTaken(string email);
        System.Threading.Tasks.Task Register(User user, Employee employee);
        Task<Employee?> GetEmployeeByUserId(Guid userId);
        System.Threading.Tasks.Task<bool> UpdatePassword(Guid userId, string oldPassword, string newPassword);
        Task<User> GetUserByEmail(string email);
    }
}
