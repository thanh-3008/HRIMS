using BusinessObject.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Entities
{
    public class Employee
    {
        [Key]
        public Guid ID { get; set; }

        [Required]
        public Guid UserID { get; set; }

        [Required]
        public Guid DepartmentID { get; set; }

        [Required, MaxLength(255)]
        public string JobTitle { get; set; }

        [Required]
        public EmploymentStatus EmploymentStatus { get; set; }
        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public User User { get; set; }
        public Department Department { get; set; }
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();
        public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }

}
