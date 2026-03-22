namespace Account_Service.Models
{
    public class BaseResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public int TotalRecord { get; set; }
    }
}
