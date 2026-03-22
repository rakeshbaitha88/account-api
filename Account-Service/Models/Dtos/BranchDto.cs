namespace Account_Service.Models.Dtos
{
    public class BranchRequest
    {
        public string BranchName { get; set; }        
        public string? Address { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? District { get; set; }
        public string? Pincode { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }        
    }
    public class BranchDto: BranchRequest
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public bool IsActive { get; set; }
    }
}
