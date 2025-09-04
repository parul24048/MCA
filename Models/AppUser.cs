using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace PMS.Models
{
    public enum Role
    {
        Admin = 1,
        ProjectManager = 2
        
        
    }
    public class AppUser 
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string FullName { get; set; } = "";

        [Required, EmailAddress, StringLength(120)]
        public string Email { get; set; } = "";

         // store a hash, not plain text
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [StringLength(500, ErrorMessage = "Password must be  8 characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{500,}$",
            ErrorMessage = "Password must be at least 8 characters and contain uppercase, lowercase, number, and special character")]

        public string PasswordHash { get; set; } = "";

        [Required]
        public Role Role { get; set; }

        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? Contectno { get; set; }

        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    

    }
}
