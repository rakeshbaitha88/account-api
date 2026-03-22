namespace Account_Data.Entities
{
    public class UserReferralCode : BaseEntity
    {
        public string? ReferralCode { get; set; }
        public string? Email { get; set; }
        public bool IsUsed { get; set; } = false;
        public int? UsedByUserId { get; set; }
        public decimal? Points { get; set; }
    }
}
