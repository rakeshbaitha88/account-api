namespace Account_Data.Entities
{
    public class DeliveryChallanItem : BaseEntity
    {
        public int DeliveryChallanId { get; set; }

        public string? QuotationNo { get; set; }
        public int? ProductServiceId { get; set; }

        public string? BatchNo { get; set; }
        public DateTime? MfgDate { get; set; }
        public DateTime? ExpDate { get; set; }

        public decimal? MRP { get; set; }
        public decimal Qty { get; set; }
        public int? UnitId { get; set; }

        public decimal Amount { get; set; }
    }

}
