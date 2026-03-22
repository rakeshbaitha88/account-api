using System.ComponentModel.DataAnnotations;

namespace Account_Service.Models.Dtos
{
    public class CompanyTeamRequestDto
    {
        [Required(ErrorMessage = "FirstName is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be in between 2 & 50 characters")]
        public string Name { get; set; }
        [StringLength(200, MinimumLength = 0, ErrorMessage = "Description must be maximum of 50 characters")]
        public string Description { get; set; }
    }
}
