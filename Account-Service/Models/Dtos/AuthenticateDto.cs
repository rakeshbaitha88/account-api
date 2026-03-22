using System.ComponentModel.DataAnnotations;

namespace Account_Service.Models.Dtos
{
    public class AuthenticateDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage ="Please enter a valid email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [StringLength(20, MinimumLength = 6, ErrorMessage = "Password must be in between 6 & 20 characters")]
        public string Password { get; set; }
    }
}
