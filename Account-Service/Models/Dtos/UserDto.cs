namespace Account_Service.Models.Dtos
{
    public class UserDto
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNo { get; set; }
        public string? ProfilePic { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public bool? IsTrial { get; set; }
        public int? TrialPeriodsReminderInDays { get; set; }
    }
}
