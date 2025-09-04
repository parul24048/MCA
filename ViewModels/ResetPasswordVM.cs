using System.ComponentModel.DataAnnotations;

namespace PMS.ViewModels
{
    public class ResetPasswordVM
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        
        
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [StringLength(8, ErrorMessage = "Password must be  8 characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must be at least 8 characters and contain uppercase, lowercase, number, and special character")]

        public string Password { get; set; } = "";

        [Required, DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Password do not match.")]
        public string ConfirmPassword { get; set; } = "";

        public string Token { get; set; } = "";
    }
}
