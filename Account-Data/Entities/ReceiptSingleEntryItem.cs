namespace Account_Data.Entities
{
    public class ReceiptSingleEntryItem : BaseEntity
    {
        public int ReceiptSingleEntryId { get; set; }
        public int ParticularAccountId { get; set; }
        public decimal? CurrentBalance { get; set; }
        public decimal Amount { get; set; }
    }
}
