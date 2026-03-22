namespace Account_Data.Entities
{
    public class PurchaseOrderItem : BaseEntity
    {

        public int PurchaseOrderId { get; set; }
        public int ProductServiceId { get; set; }

        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal DiscountPercent { get; set; }

        public decimal GstPercent { get; set; }
        public decimal Amount { get; set; }
    }
}
