using System;

namespace Account_Service.Models.Dtos
{
    public class PendingCompanyDto
    {
        public int CompanyId { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public DateTime InvitedOn { get; set; }
    }
}
