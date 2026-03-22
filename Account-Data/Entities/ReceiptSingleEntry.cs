namespace Account_Data.Entities
{
    public class ReceiptSingleEntry : BaseEntity
    {
        // ===============================
        // HEADER
        // ===============================
        public string? ReceiptNo { get; set; }
        public DateTime ReceiptDate { get; set; }
        public int AccountId { get; set; }
        public string? Narration { get; set; }
        public decimal TotalAmount { get; set; }
        public List<ReceiptSingleEntryItem> Items { get; set; } = new();
    }
}
