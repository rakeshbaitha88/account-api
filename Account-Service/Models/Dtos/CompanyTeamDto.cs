namespace Account_Service.Models.Dtos
{
    public class CompanyTeamDto
    {
        public int TeamId { get; set; }
        public int CompanyId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Users { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsInherited { get; set; }
        public string InheritedFrom { get; set; }
        public string Designation {  get; set; } = string.Empty;
        public string ProfilePic { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;
    }
}
