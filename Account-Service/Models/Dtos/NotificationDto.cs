using System;

namespace Account_Service.Models.Dtos
{
    public class NotificationRequest
    {
        public int Id { get; set; }
        public int NotificationType { get; set; }
        public int MessageId { get; set; }
        public DateTime? NotificationDate { get; set; }
        public string NotificationMode { get; set; }
        public bool IsCompleted { get; set; }
        public string WhatsAppNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }

    public class NotificationDto
    {
        public int Id { get; set; }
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

    public class NotificationTypeDto
    {
        public int Id { get; set; }
        public string NotificationType { get; set; }
    }
}
