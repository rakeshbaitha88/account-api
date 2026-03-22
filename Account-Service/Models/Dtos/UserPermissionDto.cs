namespace Account_Service.Models.Dtos
{
    public class UserPermissionDto
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Module { get; set; }
    }
}
