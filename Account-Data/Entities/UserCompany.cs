using System;

namespace Account_Data.Entities
{
    public class UserCompany : BaseEntity
    {
        public string CompanyName { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public bool IsOwner { get; set; }
        public bool IsAdmin { get; set; }
        public string MappedTeams { get; set; }
        public string Designation { get; set; } = string.Empty;
        public string Country { get; set; }
        public string Currency { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySymbol { get; set; }
    }
}

