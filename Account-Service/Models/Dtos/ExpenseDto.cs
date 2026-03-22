namespace Account_Service.Models.Dtos
{
    public class ExpenseDto: ExpenseRequestDto
    {
        public int Id { get; set; }
        public string? VendorName { get; set; }
    }

    public class ExpenseRequestDto
    {
        public int? VendorId { get; set; }
        public string? VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string? BillNo { get; set; }
        public DateTime? BillDate { get; set; }
        public string? PaymentMethod { get; set; }
        public string? SpecialNotes { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal SGST { get; set; }
        public decimal CGST { get; set; }
        public decimal RoundOff { get; set; }
        public decimal TotalAmount { get; set; }
        public List<ExpenseItemDto> Items { get; set; } = new();
    }
    public class ExpenseItemDto
    {
        public int? Id { get; set; }
        public string? NatureOfExpense { get; set; }   // Direct / Indirect
        public string? Description { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal GSTRate { get; set; }
        public decimal Amount { get; set; }
    }
}
