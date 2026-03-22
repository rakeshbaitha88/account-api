namespace Account_Data.Entities
{
    public class CompanyPermission : BaseEntity
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string Module { get; set; }
    }
}