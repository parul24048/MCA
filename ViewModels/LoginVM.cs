using System.ComponentModel.DataAnnotations;
using PMS.Models;

namespace PMS.ViewModels
{
    public class LoginVM
    {
        
        [Required(ErrorMessage = "Email is incorrect")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; } = "";




        [Required(ErrorMessage = "Password is incorrect")]
        [DataType(DataType.Password)]
        [StringLength(8, ErrorMessage = "Password must be  8  characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must be at least 8 characters and contain uppercase, lowercase, number, and special character")]

        public string Password { get; set; } = "";

        [Required]
        public Role Role { get; set; }
    }
}
