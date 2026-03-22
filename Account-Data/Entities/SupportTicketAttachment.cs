namespace Account_Data.Entities
{
    public class SupportTicketAttachment : BaseEntity
    {
        public int SupportTicketId { get; set; }

        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public string? ContentType { get; set; }
    }
}
