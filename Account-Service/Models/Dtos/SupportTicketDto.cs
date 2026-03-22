using Account_Data.Entities;

namespace Account_Service.Models.Dtos
{
    public class SupportTicketDto
    {
        public int Id { get; set; }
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

        public string? CreatedByUserName { get; set; }
        public string? AssignedToUserName { get; set; }

        // ===============================
        // SLA / TRACKING
        // ===============================
        public DateTime? ClosedOn { get; set; }

        // ===============================
        // NAVIGATION
        // ===============================
        public List<SupportTicketCommentDto> Comments { get; set; } = new();
        public List<SupportTicketAttachmentDto> Attachments { get; set; } = new();
    }
    public class SupportTicketCommentDto
    {
        public int CommentBy { get; set; }
        public string CommentByName { get; set; } = string.Empty;
        public string Comment { get; set; } = null!;
    }
    public class SupportTicketAttachmentDto
    {
        public int CommentBy { get; set; }
        public string CommentByName { get; set; } = string.Empty;
        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public string? ContentType { get; set; }
    }

    public class SupportTicketRequestDto
    {
        public string TicketNo { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string? Description { get; set; }
        public string Category { get; set; } = null!;
        public string Priority { get; set; } = null!;
        public string Status { get; set; } = null!;
        public int? AssignedToUserId { get; set; }
    }

    public class SupportTicketCommentRequestDto
    {
        public int SupportTicketId { get; set; }
        public string Comment { get; set; } = null!;
    }

    public class SupportTicketAttachmentRequestDto
    {
        public int SupportTicketId { get; set; }
        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public string? ContentType { get; set; }
    }
}
