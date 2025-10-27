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
    public class AccountRepository(ApplicationDbContext context) : Repository<User>(context), IAccountRepository
    {
        public override async Task<IEnumerable<User>> GetAll()
        {
            return await context.Users
                                .Include(u => u.Employee)
                                .ThenInclude(e => e.Department)
                                .Where(u => !u.IsDeleted)
                                .ToListAsync();
        }
        public override Task<User> GetById(Guid id)
        {
            return context.Users.Include(u => u.Employee)
                                .ThenInclude(e => e.Department)
                                .FirstOrDefaultAsync(u => u.ID == id);
        }
        public async Task<User?> Authenticate(string email, string password)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                return user;
            }
            return null;
        }

        public async Task<bool> IsEmailTaken(string email)
        {
            return await context.Users.AnyAsync(u => u.Email == email);
        }

        public async System.Threading.Tasks.Task Register(User user, Employee employee)
        {

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            employee.UserID = user.ID;
            await context.Employees.AddAsync(employee);
            await context.SaveChangesAsync();
        }

        public async Task<Employee?> GetEmployeeByUserId(Guid userId)
        {
            return await context.Employees.Include(e => e.Department)
                                           .FirstOrDefaultAsync(e => e.UserID == userId);
        }

        public async System.Threading.Tasks.Task<bool> UpdatePassword(Guid userId, string oldPassword, string newPassword)
        {
            var user = await context.Users.FindAsync(userId);

            if (user == null) return false;

            if (BCrypt.Net.BCrypt.Verify(oldPassword, user.PasswordHash))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                await context.SaveChangesAsync();
            }

            return true;
        }

        public Task<User> GetUserByEmail(string email)
        {
            return context.Users.Include(u => u.Employee)
                                .ThenInclude(e => e.Department)
                                .FirstOrDefaultAsync(u => u.Email.ToLower().Equals(email.ToLower()));
        }
    }
}
