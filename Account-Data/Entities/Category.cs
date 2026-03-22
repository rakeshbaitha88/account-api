namespace Account_Data.Entities
{
    public class Category : BaseEntity
    {
        public string CategoryType { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
