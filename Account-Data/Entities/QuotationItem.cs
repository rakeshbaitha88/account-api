
namespace Account_Data.Entities
{
    public class QuotationItem : BaseEntity
    {
        public int QuotationId { get; set; }

        public int ProductOrServiceId { get; set; }

        public decimal Qty { get; set; }
        public decimal Rate { get; set; }

        // Calculated fields
        public decimal ExclusiveRate { get; set; }

        // Discounts
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }

        // Taxes
        public decimal GSTRate { get; set; }
        public decimal GSTAmount { get; set; }

        // Item total
        public decimal TotalAmount { get; set; }
    }
}
