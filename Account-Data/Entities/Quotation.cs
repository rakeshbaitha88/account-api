namespace Account_Data.Entities
{
    public class Quotation : BaseEntity
    {
        public int? CustomerId { get; set; }
        public string QuotationNo { get; set; } = string.Empty;
        public DateTime QuotationDate { get; set; }
        public DateTime? ValidTill { get; set; }

        public string? BillingAddress { get; set; }
        public string? ShippingAddress { get; set; }

        public string? Remarks { get; set; }

        // Totals
        public decimal SubTotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal CGSTAmount { get; set; }
        public decimal SGSTAmount { get; set; }
        public decimal RoundOff { get; set; }
        public decimal TotalAmount { get; set; }

        public List<QuotationItem> Items { get; set; } = new();
    }
}
