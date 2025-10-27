using BusinessObject.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Entities
{
    public class User
    {
        [Key]
        public Guid ID { get; set; }

        [Required, MaxLength(255)]
        public string FullName { get; set; }

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; }

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; }

        public string? ProfilePicture { get; set; }

        [MaxLength(50)]
        public string? ContactNumber { get; set; }

        [Required]
        public UserRole Role { get; set; }
        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public ICollection<Department> Departments { get; set; }
        public Employee? Employee { get; set; }
        public ICollection<Payroll>? ApprovedPayrolls { get; set; }
    }

}
