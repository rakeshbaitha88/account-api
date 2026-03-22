namespace Account_Service.Models.Dtos
{
    public class QuotationDto
    {
        public int Id { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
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

        // Item list
        public List<QuotationItemDto> Items { get; set; } = new();
    }

    public class QuotationItemDto
    {
        public int Id { get; set; }
        public int QuotationId { get; set; }

        public int ProductOrServiceId { get; set; }

        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal ExclusiveRate { get; set; }

        // Discounts
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }

        // Taxes
        public decimal GSTRate { get; set; }
        public decimal GSTAmount { get; set; }

        public decimal TotalAmount { get; set; }
    }

    public class CreateQuotationRequest
    {
        public int? Id { get; set; }
        public int? CustomerId { get; set; }
        public string QuotationNo { get; set; } = string.Empty;
        public DateTime QuotationDate { get; set; }
        public DateTime? ValidTill { get; set; }

        public string? BillingAddress { get; set; }
        public string? ShippingAddress { get; set; }
        public string? Remarks { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal CGSTAmount { get; set; }
        public decimal SGSTAmount { get; set; }
        public decimal RoundOff { get; set; }
        public decimal TotalAmount { get; set; }

        public List<QuotationItemRequest> Items { get; set; } = new();
    }


    public class QuotationItemRequest
    {
        public int? Id { get; set; }
        public int ProductOrServiceId { get; set; }

        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal ExclusiveRate { get; set; }

        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }

        public decimal GSTRate { get; set; }
        public decimal GSTAmount { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
