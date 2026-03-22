namespace Account_Data.Entities
{
    public class UserInvite : BaseEntity
    {
        public string Email { get; set; }
        public string UserType { get; set; }
        public int ExpDays { get; set; }
        public string ExpStartDate { get; set; }
        public string ExpEndDate { get; set; }
        public int TeamId { get; set; }
        public string Designation { get; set; } = string.Empty;
    }
}