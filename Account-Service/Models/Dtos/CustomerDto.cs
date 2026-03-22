namespace Account_Service.Models.Dtos
{
    public class CustomerRequestDto
    {
        public string? Type { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNo { get; set; }
        public string? Address { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? District { get; set; }
        public string? Pincode { get; set; }
        public string? Gstin { get; set; }
        public decimal OpenBalance { get; set; }
        public decimal DueBalance { get; set; }
        public string? GstTwoDigit { get; set; }
        public string? PanNumber { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public DateOnly? Anniversary { get; set; }
    }
    public class CustomerDto : CustomerRequestDto
    {
        public int Id { get; set; }
    }
}
