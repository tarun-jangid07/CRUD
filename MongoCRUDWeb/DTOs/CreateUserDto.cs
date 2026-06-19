using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MongoCRUDWeb.DTOs
{
    public class CreateUserDto
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [RegularExpression("Admin|User",
            ErrorMessage = "UserType must be Admin or User")]
        public string UserType { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }
    }
}
