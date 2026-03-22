namespace Account_Data.Entities
{
    public class Contra : BaseEntity
    {
        public string? ContraNo { get; set; }
        public DateTime ContraEntryDate { get; set; }
        public string? Mode { get; set; }        // Cash / Bank / UPI
        public string? ReferenceNo { get; set; }
        public string? SpecialNotes { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TotalAmount { get; set; }
        public List<ContraItem> Items { get; set; } = new();
    }
}
