using BusinessObject.Entities;
using BusinessObject.Enum;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<SystemSettings> SystemSettings { get; set; }
        public DbSet<BusinessObject.Entities.Task> Tasks { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<FeedBack> FeedBacks { get; set; }
        public DbSet<JobPost> JobPosts { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<BusinessObject.Entities.Task>()
            .HasOne(t => t.Employee)
            .WithMany(e => e.Tasks)
            .HasForeignKey(t => t.AssignedTo)
            .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Department>()
            .HasOne(t => t.Manager)
            .WithMany(e => e.Departments)
            .HasForeignKey(t => t.ManagerID)
            .OnDelete(DeleteBehavior.NoAction);

            string HashPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password);

            var adminId = Guid.NewGuid();
            var hrManagerId = Guid.NewGuid();
            var itManagerId = Guid.NewGuid();

            var employeeUsers = new List<User>
            {
                new() { ID = adminId, FullName = "Admin User", Email = "admin@gmail.com", PasswordHash = HashPassword("aA@123"), Role = UserRole.Admin, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { ID = hrManagerId, FullName = "HR Manager", Email = "hr@gmail.com", PasswordHash = HashPassword("aA@123"), Role = UserRole.HR, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { ID = itManagerId, FullName = "IT Manager", Email = "it@gmail.com", PasswordHash = HashPassword("aA@123"), Role = UserRole.Manager, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

            Guid depID1 = Guid.NewGuid();
            Guid depID2 = Guid.NewGuid();
            Guid depID3 = Guid.NewGuid();
            Guid depID4 = Guid.NewGuid();

            var departments = new List<Department>
            {
                new() { ID = depID1, Name = "Hành chính nhân sự", ManagerID = hrManagerId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { ID = depID3, Name = "IT", ManagerID = itManagerId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { ID = depID4, Name = "Ban giám đốc", ManagerID = adminId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

            builder.Entity<Department>().HasData(departments);

            var employees = new List<Employee>
            {
                new() { ID = Guid.NewGuid(), UserID = hrManagerId, DepartmentID = depID1, JobTitle = "HR Manager", EmploymentStatus = EmploymentStatus.Active, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { ID = Guid.NewGuid(), UserID = itManagerId, DepartmentID = depID3, JobTitle = "IT Manager", EmploymentStatus = EmploymentStatus.Active, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { ID = Guid.NewGuid(), UserID = adminId, DepartmentID = depID4, JobTitle = "President", EmploymentStatus = EmploymentStatus.Active, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

            for (int i = 1; i <= 6; i++)
            {
                var userId = Guid.NewGuid();
                employeeUsers.Add(new User { ID = userId, FullName = $"IT Employee {i}", Email = $"it{i}@gmail.com", PasswordHash = HashPassword("aA@123"), Role = UserRole.Employee, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
                employees.Add(new Employee { ID = Guid.NewGuid(), UserID = userId, DepartmentID = depID3, JobTitle = "IT Staff", EmploymentStatus = EmploymentStatus.Active, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
            }

            builder.Entity<User>().HasData(employeeUsers);
            builder.Entity<Employee>().HasData(employees);

            var contracts = new List<Contract>();
            var attendances = new List<Attendance>();
            var leaveRequests = new List<LeaveRequest>();
            var payrolls = new List<Payroll>();
            var tasks = new List<BusinessObject.Entities.Task>();

            foreach (var emp in employees)
            {
                var salary = 2500;
                contracts.Add(new Contract { ID = Guid.NewGuid(), EmployeeID = emp.ID, Salary = salary, StartDate = DateTime.UtcNow.AddYears(-1), EndDate = DateTime.UtcNow.AddYears(1), ContractType = ContractType.Permanent, SalaryTerms = "Lương cố định", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
                attendances.Add(new Attendance { ID = Guid.NewGuid(), EmployeeID = emp.ID, CheckIn = DateTime.UtcNow.AddHours(-9), CheckOut = DateTime.UtcNow, WorkHours = 8, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
                leaveRequests.Add(new LeaveRequest { ID = Guid.NewGuid(), EmployeeID = emp.ID, LeaveType = LeaveType.AnnualLeave, StartDate = DateTime.UtcNow.AddDays(-5), EndDate = DateTime.UtcNow.AddDays(-3), Reason = "Nghỉ phép", Status = BusinessObject.Enum.LeaveStatus.Pending, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
                payrolls.Add(new Payroll { ID = Guid.NewGuid(), EmployeeID = emp.ID, BasicSalary = salary, Bonus = 200, Deductions = 50, NetSalary = salary + 150, PaymentDate = DateTime.UtcNow, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
                tasks.Add(new BusinessObject.Entities.Task { ID = Guid.NewGuid(), AssignedTo = emp.ID, DepartmentID = emp.DepartmentID, Title = "Công việc hàng ngày", Description = "Hoàn thành nhiệm vụ", Status = BusinessObject.Enum.TaskStatus.InProgress, StartDate = DateTime.UtcNow, EndDate = DateTime.UtcNow.AddDays(3), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
            }

            builder.Entity<Contract>().HasData(contracts);
            builder.Entity<Attendance>().HasData(attendances);
            builder.Entity<LeaveRequest>().HasData(leaveRequests);
            builder.Entity<Payroll>().HasData(payrolls);
            builder.Entity<BusinessObject.Entities.Task>().HasData(tasks);
        }

    }
}
