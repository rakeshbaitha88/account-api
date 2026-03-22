using System;

namespace Account_Service.Models.Dtos
{
    public class UserCompanyDto
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public bool IsAdmin { get; set; }
        public DateTime CreatedOn { get; set; }

        public string Country { get; set; }
        public string Currency { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySymbol { get; set; }
        public string Designation { get; set; } = string.Empty;
    }
}

