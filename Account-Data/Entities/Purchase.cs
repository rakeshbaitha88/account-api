namespace Account_Data.Entities
{
    public class Purchase : BaseEntity
    {
        // Basic Details
        public int? VendorId { get; set; }
        public string? BillNo { get; set; }
        public DateTime BillDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? BillingAddress { get; set; }
        public string? PlaceOfSupply { get; set; }
        public string? Remarks { get; set; }

        // Calculated Values
        public decimal SubTotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDue { get; set; }

        // Navigation
        public List<PurchaseItem> Items { get; set; } = new List<PurchaseItem>();
    }
}
