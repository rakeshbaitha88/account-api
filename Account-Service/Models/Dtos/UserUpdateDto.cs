using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Account_Service.Models.Dtos
{
    public class UserUpdateDto
    {
        [Required(ErrorMessage = "FirstName is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "FirstName must be in between 1 & 50 characters")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "LastName is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "LastName must be in between 1 & 50 characters")]
        public string LastName { get; set; }

        public string PhoneNo { get; set; }
    }

}
