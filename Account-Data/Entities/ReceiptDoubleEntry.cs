
namespace Account_Data.Entities
{
    public class ReceiptDoubleEntry : BaseEntity
    {
        public string? ReceiptNo { get; set; }
        public DateTime ReceiptDate { get; set; }
        public string? Narration { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public List<ReceiptDoubleEntryItem> Items { get; set; } = new();
    }
}
