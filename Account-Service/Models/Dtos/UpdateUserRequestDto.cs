namespace Account_Service.Models.Dtos
{
    public class UpdateUserRequestDto
    {
        public string Designation { get; set; } = string.Empty;
        public int TeamId { get; set; }
    }
}
