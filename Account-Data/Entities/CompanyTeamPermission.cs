namespace Account_Data.Entities
{
    public class CompanyTeamPermission : BaseEntity
    {
        public int TeamId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string Module { get; set; }
    }
}