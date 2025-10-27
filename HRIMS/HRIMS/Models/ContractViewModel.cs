using BusinessObject.Enum;

namespace HRIMS.Models
{
    public class ContractViewModel
    {
        public Guid ID { get; set; }
        public Guid EmployeeID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ContractType ContractType { get; set; }
        public string SalaryTerms { get; set; }
        public decimal Salary { get; set; }
    }

}
