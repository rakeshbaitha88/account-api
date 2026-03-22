namespace Account_Service.Models.Dtos
{
    public class PurchaseDto
    {
        public int Id { get; set; }
        public int? VendorId { get; set; }
        public string? VendorName { get; set; }
        public string? BillNo { get; set; }
        public DateTime BillDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? BillingAddress { get; set; }
        public string? PlaceOfSupply { get; set; }
        public string? Remarks { get; set; }

        // Totals
        public decimal SubTotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDue { get; set; }

        // Items
        public List<PurchaseItemDto> Items { get; set; } = new();
    }
    public class PurchaseItemDto
    {
        public int Id { get; set; }
        public int? ProductServiceId { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal Amount { get; set; }
    }

    public class PurchaseRequestDto
    {
        public int? VendorId { get; set; }
        public string? BillNo { get; set; }
        public DateTime BillDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? BillingAddress { get; set; }
        public string? PlaceOfSupply { get; set; }
        public string? Remarks { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDue { get; set; }

        // Items
        public List<PurchaseItemRequestDto> Items { get; set; } = new();
    }
    public class PurchaseItemRequestDto
    {
        public int? Id { get; set; }
        public int? ProductServiceId { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal Amount { get; set; }
    }

}
