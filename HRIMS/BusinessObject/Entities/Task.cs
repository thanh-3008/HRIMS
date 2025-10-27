using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

namespace BusinessObject.Entities
{
    public class Task
    {
        [Key]
        public Guid ID { get; set; }

        [Required]
        public Guid AssignedTo { get; set; }

        [Required]
        public Guid DepartmentID { get; set; }

        [Required, MaxLength(255)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public Enum.TaskStatus Status { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey(nameof(AssignedTo))]
        public Employee Employee { get; set; }
        public Department Department { get; set; }
    }

}
