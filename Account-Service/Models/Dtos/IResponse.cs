namespace Account_Service.Models.Dtos
{
    public interface IResponse
    {
        string Status { get; set; }
        string Message { get; set; }
        int TotalCount { get; set; }
    }
}
