namespace Account_Data.Entities
{
    public class EmailConfig : BaseEntity
    {
        public string DisplayName { get; set; }

        public string SmtpServer { get; set; }

        public int SmtpPort { get; set; }

        public string SmtpUsername { get; set; }

        public string SmtpPassword { get; set; }
    }
}
