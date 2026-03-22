namespace Account_Data.Entities
{
    public class CompanyUser : BaseEntity
    {
        public int UserCompanyId { get; set; }
        public string Email { get; set; }
        public int UserId { get; set; }
        public string UserType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string TeamName { get; set; }
        public string CompanyName { get; set; }
        public int ExtensionNo { get; set; }
        public int TeamId { get; set; }
        public bool IsAdmin { get; set; }
        public string Designation { get; set; } = string.Empty;
        public string ProfilePic { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;

        public string UserNo { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int ReportingUserId { get; set; }
        public string LocationId { get; set; }

    }
}