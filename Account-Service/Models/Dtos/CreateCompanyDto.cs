using System.ComponentModel.DataAnnotations;

namespace Account_Service.Models.Dtos
{
	public class CreateCompanyDto
	{
        [Required(ErrorMessage = "Company Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Company Name must be in between 2 & 50 characters")]
        public string CompanyName { get; set; }
        public string? Address { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? District { get; set; }
        public string? Pincode { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? MSMENumber { get; set; }
        public string? CompanyCIN { get; set; }
        public string? RegistrationType { get; set; }
        public string? CurrencySymbol { get; set; }
        public string? GSTNumber { get; set; }
        public string? PanNumber { get; set; }
        public string? CompanyLogo { get; set; }
        public string? AuthorizedSign { get; set; }
    }
}

