namespace Account_Service.Models.Dtos
{
    public class PurchaseOrderDto
    {
        public int Id { get; set; }
        public int? VendorId { get; set; }
        public string? VendorName { get; set; }

        public string? BillingAddress { get; set; }
        public string? ShippingAddress { get; set; }
        public string? PONo { get; set; }
        public DateTime? PODate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Remarks { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal SgstTotal { get; set; }
        public decimal CgstTotal { get; set; }
        public decimal AutoRoundOff { get; set; }
        public decimal TotalAmount { get; set; }

        public List<PurchaseOrderItemDto> Items { get; set; } = new();
    }

    public class PurchaseOrderItemDto
    {
        public int Id { get; set; }
        public int ProductServiceId { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal GstPercent { get; set; }
        public decimal Amount { get; set; }
    }

    public class PurchaseOrderRequestDto
    {
        public int? VendorId { get; set; }
        public string? BillingAddress { get; set; }
        public string? ShippingAddress { get; set; }

        public string? PONo { get; set; }
        public DateTime? PODate { get; set; }
        public DateTime? DueDate { get; set; }

        public string? Remarks { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal SgstTotal { get; set; }
        public decimal CgstTotal { get; set; }
        public decimal IgstTotal { get; set; }
        public decimal AutoRoundOff { get; set; }
        public decimal TotalAmount { get; set; }

        public List<PurchaseOrderItemRequestDto> Items { get; set; } = new();
    }

    public class PurchaseOrderItemRequestDto
    {
        public int? Id { get; set; }
        public int ProductServiceId { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal GstPercent { get; set; }
        public decimal Amount { get; set; }
    }
}
