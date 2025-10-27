using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Entities
{
    public class Attendance
    {
        [Key]
        public Guid ID { get; set; }

        [Required]
        public Guid EmployeeID { get; set; }

        [Required]
        public DateTime CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }

        public decimal WorkHours { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsReported { get; set; } = false;
        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Property
        public Employee Employee { get; set; }
    }

}
