using Account_Service.Enum;
using Account_Service.Models;

namespace Account_Service.Extensions
{
    public static class ResponseExtension
    {
        public static ResponseList<IEnumerable<T>> ToResult<T>(this IEnumerable<T> result, StatusResponse status, int totalRecord, string message = "Success fetched")
        {
            return new ResponseList<IEnumerable<T>>()
            {
                Status = status.ToString(),
                Message = message,
                //ErrorMessage = status == StatusResponse.Failure ? message : null,
                TotalRecord = totalRecord,
                Model = result
            };
        }
        public static ResponseList<T> ToResult<T>(this T result, string status, int totalRecord, string message = "Success fetched")
        {
            return new ResponseList<T>()
            {
                Status = status.ToString(),
                Message = message,
                // ErrorMessage = status == StatusResponse.Failure ? message : null,
                TotalRecord = totalRecord,
                Model = result
            };
        }
        public static Response<T> ToResult<T>(this T status, string message)
        {
            return new Response<T>()
            {
                Status = status.ToString(),
                Message = message,
                // ErrorMessage = status == StatusResponse.Failure ? message : null,
            };
        }
        public static Response<T> ToResult<T>(this T result, int totalRecord, StatusResponse status, string message = "Success fetched")
        {
            return new Response<T>()
            {
                Status = status.ToString(),
                Message = message,
                // ErrorMessage = status == StatusResponse.Failure ? message : null,
                Model = result,
                TotalRecord = totalRecord
            };
        }
        public static BaseResponse ToResult(this StatusResponse status, string message = "Success fetched")
        {
            return new BaseResponse()
            {
                Status = status.ToString(),
                Message = message,
                //ErrorMessage = status == StatusResponse.Failure ? message : null
            };
        }
        public static BaseResponse ToResult(this StatusResponse status, int totalRecord, string message = "Success fetched")
        {
            return new BaseResponse()
            {
                Status = status.ToString(),
                Message = message,
                TotalRecord = totalRecord
                //ErrorMessage = status == StatusResponse.Failure ? message : null
            };
        }
    }
}
