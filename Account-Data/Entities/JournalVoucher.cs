
namespace Account_Data.Entities
{
    public class JournalVoucher : BaseEntity
    {
        public string? JVNo { get; set; }
        public DateTime JVDate { get; set; }

        public string? ReferenceNo { get; set; }
        public string? SpecialNotes { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TotalAmount { get; set; }
        public List<JournalVoucherEntry> Entries { get; set; } = new();
    }
}
