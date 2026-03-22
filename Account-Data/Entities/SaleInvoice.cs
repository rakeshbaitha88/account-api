namespace Account_Data.Entities
{
    public class SaleInvoice : BaseEntity
    {
        public int CustomerId { get; set; }
        public string? MobileNo { get; set; }
        public string? Email { get; set; }
        public string? BillingAddress { get; set; }
        public string? PlaceOfSupply { get; set; }
        public string? ShippingAddress { get; set; }
        public string InvoiceNo { get; set; } = null!;
        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Remarks { get; set; }
        public decimal Subtotal { get; set; }
        public decimal VATTax15Percentage { get; set; }
        public decimal Discount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal TotalDue { get; set; }
    }
}
