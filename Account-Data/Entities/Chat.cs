namespace Account_Data.Entities
{
    public class Chat : BaseEntity
    {
        public int UserId { get; set; }
        public string? Message { get; set; }
    }
}
