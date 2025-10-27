using BusinessObject.Enum;
using System;
using System.ComponentModel.DataAnnotations;

namespace HRIMS.Models
{
    public class RegisterViewModel
    {
        [Required, MaxLength(255)]
        public string FullName { get; set; }

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public UserRole Role { get; set; }

        // Employee Details
        public Guid DepartmentID { get; set; }
        public string JobTitle { get; set; }
        public EmploymentStatus EmploymentStatus { get; set; }
    }
}
