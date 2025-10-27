using System.ComponentModel.DataAnnotations;

namespace HRIMS.Models
{
    public class ForgotPasswordViewModel
    {
        [Required]
        public string Email { get; set; }
    }
}
