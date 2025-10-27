using BusinessObject.Enum;
using System.ComponentModel.DataAnnotations;

namespace HRIMS.Models
{
    public class LeaveRequestViewModel
    {

        [Required]
        public LeaveType LeaveType { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public string Reason { get; set; }
    }
}
