namespace Account_Data.Entities
{
    public class ExpenseItem : BaseEntity
    {
        public int ExpenseId { get; set; }
        public string? NatureOfExpense { get; set; }   // Direct / Indirect
        public string? Description { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal GSTRate { get; set; }
        public decimal Amount { get; set; }
    }
}
