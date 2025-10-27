using BusinessObject.Enum;

namespace HRIMS.Models
{
    public class UserViewModel
    {
        public Guid ID { get; set; }

        // User Info
        public string FullName { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }

        // Employee Info
        public string DepartmentName { get; set; }
        public string JobTitle { get; set; }
        public EmploymentStatus EmploymentStatus { get; set; }
    }

}
