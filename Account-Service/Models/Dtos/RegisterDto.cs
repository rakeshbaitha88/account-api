using System.ComponentModel.DataAnnotations;

namespace Account_Service.Models.Dtos
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "FirstName is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "FirstName must be in between 1 & 50 characters")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "LastName is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "LastName must be in between 1 & 50 characters")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [StringLength(10, MinimumLength = 6, ErrorMessage = "Password must be in between 6 & 10 characters")]
        public string Password { get; set; }

        [StringLength(12, MinimumLength = 0, ErrorMessage = "PhoneNo must be in between 0 & 12 characters")]
        public string PhoneNo { get; set; } = string.Empty;

        public int RoleId { get; set; }
        public string? ReferralCode { get; set; }
    }

    public class RegisterUserWithCompanyDto: RegisterDto
    { 
     public CreateCompanyDto CompanyDetails { get; set; }
    }

    public class NewRegisterDto
    {
        public string PhoneOrEmail { get; set; } = string.Empty;
        public string? ReferralCode { get; set; }
    }
}
