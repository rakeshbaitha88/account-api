namespace Account_Service.Models.Dtos
{
    public class ContraDto: ContraRequestDto
    {
        public int Id { get; set; }
    }
    public class ContraRequestDto
    {
        public string? ContraNo { get; set; }
        public DateTime ContraEntryDate { get; set; }
        public string? Mode { get; set; }
        public string? ReferenceNo { get; set; }
        public string? SpecialNotes { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TotalAmount { get; set; }
        public List<ContraItemDto> Items { get; set; } = new();
    }
    public class ContraItemDto
    {
        public int? Id { get; set; }
        public string? Account { get; set; }
        public string? Description { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
