using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Account_Service.Models.Dtos
{
    public class UpdateUserRequestNewDto
    {
        public string Designation { get; set; } = string.Empty;
        public int TeamId { get; set; }
        public string UserNo { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int ReportingUserId { get; set; }
        public string LocationId { get; set; } = string.Empty;
    }
}
