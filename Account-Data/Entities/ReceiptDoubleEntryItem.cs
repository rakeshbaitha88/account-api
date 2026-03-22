
namespace Account_Data.Entities
{
    public class ReceiptDoubleEntryItem : BaseEntity
    {
        public int ReceiptDoubleEntryId { get; set; }
        public int ParticularAccountId { get; set; }
        public decimal? CurrentBalance { get; set; }
        public string? BalanceType { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
