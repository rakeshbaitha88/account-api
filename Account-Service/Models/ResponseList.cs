namespace Account_Service.Models
{
    public class ResponseList<T> : BaseResponse
    {
        public int TotalRecord { get; set; }
        int TotalPages { get; }
        bool HasPreviousPage { get; }
        bool HasNextPage { get; }
        public T? Model { get; set; }
    }
}
