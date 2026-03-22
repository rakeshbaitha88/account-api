namespace Account_Service.Models.Dtos
{
    public class ReceiptDoubleEntryDto : ReceiptDoubleEntryRequestDto
    {
        public int Id { get; set; }
        public string? AccountName { get; set; }
    }
    public class ReceiptDoubleEntryRequestDto
    {
        public string? ReceiptNo { get; set; }
        public DateTime ReceiptDate { get; set; }
        public string? Narration { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public List<ReceiptDoubleEntryItemDto> Items { get; set; } = new();
    }
    public class ReceiptDoubleEntryItemDto
    {
        public int? Id { get; set; }
        public int ReceiptDoubleEntryId { get; set; }
        public int ParticularAccountId { get; set; }
        public decimal? CurrentBalance { get; set; }
        public string? BalanceType { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
