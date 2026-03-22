namespace Account_Data.Entities
{
    public class PurchaseOrder : BaseEntity
    {

        public int? VendorId { get; set; }
        public string? BillingAddress { get; set; }
        public string? ShippingAddress { get; set; }

        public string? PONo { get; set; }
        public DateTime? PODate { get; set; }
        public DateTime? DueDate { get; set; }

        public string? Remarks { get; set; }

        // AMOUNTS
        public decimal SubTotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal SgstTotal { get; set; }
        public decimal CgstTotal { get; set; }
        public decimal AutoRoundOff { get; set; }
        public decimal TotalAmount { get; set; }
        public List<PurchaseOrderItem> Items { get; set; } = new();
    }
}
