using System.Text.Json.Serialization;

namespace Account_Data.Entities
{
    public class User : BaseEntity
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNo { get; set; } = string.Empty;
        public string? ProfilePic { get; set; } = string.Empty;

        [JsonIgnore]
        public string? Password { get; set; }
        [JsonIgnore]
        public string? PasswordSalt { get; set; }
        [JsonIgnore]
        public string? VerificationCode { get; set; }
        [JsonIgnore]
        public bool IsVerified { get; set; }

        public int RoleId { get; set; }

        [JsonIgnore]
        public bool? IsTrial { get; set; }

        [JsonIgnore]
        public int? TrialPeriods { get; set; }
        public string? ReferralCode { get; set; }

        public string? LoginId { get; set; }
    }
}