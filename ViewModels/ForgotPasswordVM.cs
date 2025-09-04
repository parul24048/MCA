using System.ComponentModel.DataAnnotations;

namespace PMS.ViewModels
{
    public class ForgotPasswordVM
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";
    }
}
