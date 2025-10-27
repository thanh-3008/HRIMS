using System.ComponentModel.DataAnnotations;

namespace HRIMS.Models
{
    public class TaskViewModel
    {
        public Guid? ID { get; set; }

        [Required]
        [Display(Name = "Assigned To")]
        public Guid AssignedTo { get; set; }

        [Required]
        [Display(Name = "Department")]
        public Guid DepartmentID { get; set; }

        [Required]
        [MaxLength(255)]
        [Display(Name = "Task Title")]
        public string Title { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required]
        [EnumDataType(typeof(BusinessObject.Enum.TaskStatus))]
        [Display(Name = "Status")]
        public BusinessObject.Enum.TaskStatus Status { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
    }

}
