namespace Account_Service.Models.Dtos
{
    public class CreditNoteDto
    {
        public int Id { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? BillingAddress { get; set; }
        public string? PlaceOfSupply { get; set; }
        public string? ShippingAddress { get; set; }

        public decimal Subtotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal IGST { get; set; }
        public decimal AutoRoundOff { get; set; }
        public decimal TotalAmount { get; set; }

        public string? SpecialNotes { get; set; }

        public List<CreditNoteItemDto> Items { get; set; }
    }

    public class CreditNoteItemDto
    {
        public int Id { get; set; }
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

    public class CreditNoteRequestDto
    {
        public int? CustomerId { get; set; }
        public string? BillingAddress { get; set; }
        public string? PlaceOfSupply { get; set; }
        public string? ShippingAddress { get; set; }

        public decimal Subtotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal IGST { get; set; }
        public decimal AutoRoundOff { get; set; }
        public decimal TotalAmount { get; set; }

        public string? SpecialNotes { get; set; }

        public List<CreditNoteItemRequestDto> Items { get; set; }
    }

    public class CreditNoteItemRequestDto
    {
        public int? Id { get; set; }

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
