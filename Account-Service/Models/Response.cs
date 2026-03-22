namespace Account_Service.Models
{
    public class Response<T> : BaseResponse
    {
        public T Model { get; set; }
    }
}
