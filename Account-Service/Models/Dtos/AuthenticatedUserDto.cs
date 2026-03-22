using System.Collections.Generic;

namespace Account_Service.Models.Dtos
{
    public class AuthenticatedUserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public string PhoneNo { get; set; } = string.Empty;
        public string ProfilePic { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string? RoleName { get; set; }

        public int CompanyId { get; set; }
    }
}
