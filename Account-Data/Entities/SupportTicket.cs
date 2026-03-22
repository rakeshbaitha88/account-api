namespace Account_Data.Entities
{
    public class SupportTicket : BaseEntity
    {
        // ===============================
        // BASIC DETAILS
        // ===============================
        public string TicketNo { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string? Description { get; set; }

        // ===============================
        // RELATIONS
        // ===============================
        public string Category { get; set; } = null!;
        public string Priority { get; set; } = null!;
        public string Status { get; set; } = null!;

        // ===============================
        // USER INFO
        // ===============================
        public int CreatedByUserId { get; set; }
        public int? AssignedToUserId { get; set; }

        // ===============================
        // SLA / TRACKING
        // ===============================
        public DateTime? ClosedOn { get; set; }

        // ===============================
        // NAVIGATION
        // ===============================
        public List<SupportTicketComment> Comments { get; set; } = new();
        public List<SupportTicketAttachment> Attachments { get; set; } = new();
    }
}
