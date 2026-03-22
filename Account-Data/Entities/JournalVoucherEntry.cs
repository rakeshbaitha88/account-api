
namespace Account_Data.Entities
{
    public class JournalVoucherEntry : BaseEntity
    {
        public int JournalVoucherId { get; set; }
        public int AccountId { get; set; }
        public string? AccountName { get; set; }
        public string? Description { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
