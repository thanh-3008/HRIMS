using System.ComponentModel.DataAnnotations;

namespace HRIMS.Models
{
    public class DepartmentViewModel
    {
        public Guid? ID { get; set; }

        [Required, MaxLength(255)]
        public string Name { get; set; }

        public Guid ManagerID { get; set; }
    }
}
