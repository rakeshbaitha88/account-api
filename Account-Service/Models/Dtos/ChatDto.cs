
namespace Account_Service.Models.Dtos
{
    public class ChatDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? Message { get; set; }
    }
    public class ChatRequestDto
    {
        public int UserId { get; set; }
        public string? Message { get; set; }
    }
}
