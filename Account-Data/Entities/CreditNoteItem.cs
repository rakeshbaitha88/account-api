namespace Account_Data.Entities
{
    public class CreditNoteItem : BaseEntity
    {
        public int CreditNoteId { get; set; }

        public int? ProductServiceId { get; set; }
        public string? BatchNo { get; set; }
        public DateTime? MfgDate { get; set; }
        public DateTime? ExpDate { get; set; }
        public decimal? MRP { get; set; }

        public string? InvoiceNo { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public decimal? InvoiceQty { get; set; }

        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal? DiscountPercentage { get; set; }

        public decimal? GstRate { get; set; }
        public decimal? CessPercentage { get; set; }

        public decimal Amount { get; set; }
    }

}
