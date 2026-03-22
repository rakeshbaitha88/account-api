using System;
using System.ComponentModel.DataAnnotations;

namespace Account_Service.Models.Dtos
{
    public class UserInviteDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        public string Email { get; set; }
        [StringLength(2, MinimumLength = 2, ErrorMessage = "UserType will be of 2 digits only")]
        public string UserType { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "ExpDays must be a valid data")]
        public int ExpDays { get; set; }
        public string ExpStartDate { get; set; }
        public string ExpEndDate { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "TeamId must be greater than 0")]
        public int TeamId { get; set; }
        public string Designation {  get; set; } = string.Empty;
    }
}
