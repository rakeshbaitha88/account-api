
namespace Account_Service.Models.Dtos
{
    public class ReceiptSingleEntryDto: ReceiptSingleEntryRequestDto
    {
        public int Id { get; set; }
        public string? AccountName { get; set; }
    }
    public class ReceiptSingleEntryRequestDto
    {
        public string? ReceiptNo { get; set; }
        public DateTime ReceiptDate { get; set; }
        public int AccountId { get; set; }
        public string? Narration { get; set; }
        public decimal TotalAmount { get; set; }
        public List<ReceiptSingleEntryItemDto> Items { get; set; } = new();
    }
    public class ReceiptSingleEntryItemDto
    {
        public int? Id { get; set; }
        public int? ReceiptSingleEntryId { get; set; }
        public int ParticularAccountId { get; set; }
        public string? ParticularAccountName { get; set; }
        public decimal? CurrentBalance { get; set; }
        public decimal Amount { get; set; }
    }
}
