
namespace Account_Data.Entities
{
    public class Expense : BaseEntity
    {
        public int? VendorId { get; set; }
        public string? VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string? BillNo { get; set; }
        public DateTime? BillDate { get; set; }
        public string? PaymentMethod { get; set; } // Cash, Bank, UPI etc.
        public string? SpecialNotes { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal SGST { get; set; }
        public decimal CGST { get; set; }
        public decimal RoundOff { get; set; }
        public decimal TotalAmount { get; set; }
        public List<ExpenseItem> Items { get; set; } = new();
    }
}
