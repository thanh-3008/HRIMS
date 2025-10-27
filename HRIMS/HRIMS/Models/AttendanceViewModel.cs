using System.ComponentModel.DataAnnotations;

namespace HRIMS.Models
{
    public class AttendanceViewModel
    {
        public Guid ID { get; set; }
        public Guid EmployeeID { get; set; }

        [Required]
        public DateTime CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }

        public decimal WorkHours => CheckOut.HasValue ? (decimal)(CheckOut.Value - CheckIn).TotalHours : 0;
    }

}
