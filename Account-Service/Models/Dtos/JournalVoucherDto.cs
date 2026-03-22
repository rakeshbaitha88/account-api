
namespace Account_Service.Models.Dtos
{
    public class JournalVoucherDto: JournalVoucherRequestDto
    {
        public int Id { get; set; }
    }
    public class JournalVoucherRequestDto
    {
        public string? JVNo { get; set; }
        public DateTime JVDate { get; set; }
        public string? ReferenceNo { get; set; }
        public string? SpecialNotes { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TotalAmount { get; set; }
        public List<JournalVoucherEntryDto> Entries { get; set; } = new();
    }
    public class JournalVoucherEntryDto
    {
        public int? Id { get; set; }
        public int? JournalVoucherId { get; set; }
        public int AccountId { get; set; }
        public string? AccountName { get; set; }
        public string? Description { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
