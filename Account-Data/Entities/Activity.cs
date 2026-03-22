namespace Account_Data.Entities
{
    public class Activity : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Module { get; set; }
        public string Feature { get; set; }
    }
}