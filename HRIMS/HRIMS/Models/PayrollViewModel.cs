using System.ComponentModel.DataAnnotations;

namespace HRIMS.Models
{
    public class PayrollViewModel
    {
        public Guid? ID { get; set; }

        [Required]
        [Display(Name = "Employee")]
        public Guid EmployeeID { get; set; }

        [Display(Name = "Basic Salary")]
        public decimal BasicSalary { get; set; }

        [Display(Name = "Bonus")]
        public decimal Bonus { get; set; }

        [Display(Name = "Deductions")]
        public decimal Deductions { get; set; }

        [Display(Name = "Net Salary")]
        public decimal NetSalary { get; set; }

        [Required]
        [Display(Name = "Payment Date")]
        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; }
    }

}
