using System;

namespace Account_Data.Entities
{
    public class Notification : BaseEntity
    {
        public int NotificationType { get; set; }
        public string NotificationTypeName { get; set; }
        public int MessageId { get; set; }
        public string Message { get; set; }
        public DateTime? NotificationDate { get; set; }
        public string NotificationMode { get; set; }
        public bool IsCompleted { get; set; }
        public string WhatsAppNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }
}
