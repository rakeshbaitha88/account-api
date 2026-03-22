using System;

namespace Account_Service.Models.Dtos
{
    public class SaleInvoiceRequestDto
    {
        public int CustomerId { get; set; }
        public string? MobileNo { get; set; }
        public string? Email { get; set; }
        public string? BillingAddress { get; set; }
        public string? PlaceOfSupply { get; set; }
        public string? ShippingAddress { get; set; }
        public string? InvoiceNo { get; set; } = null!;
        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Remarks { get; set; }
        public decimal Subtotal { get; set; }
        public decimal VATTax15Percentage { get; set; }
        public decimal Discount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal TotalDue { get; set; }
        public List<SaleInvoiceItemsDetailsDto> SaleInvoiceItemsDetails { get; set; } = new List<SaleInvoiceItemsDetailsDto>();
    }
    public class SaleInvoiceDto: SaleInvoiceRequestDto
    {
        public int Id { get; set; }
    }
    public class SaleInvoiceItemsDetailsDto
    {
        public int ProductServiceId { get; set; }
        public string? HSNCode { get; set; }
        public decimal Qty { get; set; }
        public int UnitId { get; set; }
        public decimal Rate { get; set; } = 0;
        public decimal GSTPercentage { get; set; } = 0;
        public decimal DisPercentage { get; set; } = 0;
        public decimal Amount { get; set; } = 0;
    }
}
