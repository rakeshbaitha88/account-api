
namespace Account_Data.Entities
{
    public class CompanyTeam : BaseEntity
    {
        public int TeamId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Users { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsInherited { get; set; }
        public string InheritedFrom { get; set; }
    }
}