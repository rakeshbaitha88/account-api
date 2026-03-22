namespace Account_Data.Entities
{
    public class CreditNote : BaseEntity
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

        // Navigation
        public List<CreditNoteItem> Items { get; set; }
    }

}
