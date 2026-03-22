namespace Account_Service.Models.Dtos
{
    public class DeliveryChallanDto : DeliveryChallanRequestDto
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }

        public List<DeliveryChallanItemDto> Items { get; set; }
    }
    public class DeliveryChallanRequestDto
    {
        public int? CustomerId { get; set; }
        public string? BillingAddress { get; set; }
        public string? ShippingAddress { get; set; }

        public string? ChallanNo { get; set; }
        public DateTime? ChallanDate { get; set; }

        public string? PONo { get; set; }
        public DateTime? PODate { get; set; }

        public string? SpecialNotes { get; set; }
        public decimal Subtotal { get; set; }

        public List<DeliveryChallanItemDto> Items { get; set; }
    }
    public class DeliveryChallanItemDto
    {
        public int? Id { get; set; }
        public string? QuotationNo { get; set; }
        public int? ProductServiceId { get; set; }

        public string? BatchNo { get; set; }
        public DateTime? MfgDate { get; set; }
        public DateTime? ExpDate { get; set; }

        public decimal? MRP { get; set; }
        public decimal Qty { get; set; }
        public int? UnitId { get; set; }
        public string? UnitName { get; set; }

        public decimal Amount { get; set; }
    }


}
