using System;

namespace Account_Service.Models.Dtos
{
    public class CompanyDto
    {
        public int? Id { get; set; }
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
        public string? ActivationKey { get; set; }
        public DateTime? ValidUpto { get; set; }
        public bool IsActivationKeyActive { get; set; } = false;
        public bool IsActive { get; set; }
    }
}
