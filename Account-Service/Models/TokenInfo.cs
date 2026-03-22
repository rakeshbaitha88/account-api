namespace Account_Service.Models
{
    public class TokenInfo
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public int RoleId { get; set; }
        public int CompanyId { get; set; }
        public int? BranchId { get; set; }
        public string DbConnection { get; set; }
        public DateTime CurrentTime { get; set; }
    }
}
