namespace Account_Data.Entities
{
    public class SupportTicketComment : BaseEntity
    {
        public int SupportTicketId { get; set; }

        public string Comment { get; set; } = null!;
    }
}
