using Account_Repository.Interface;
using Account_Service.Interface;

namespace Account_Service.Implementation
{
    public class EmailConfigService : IEmailConfigService
    {
        private readonly IEmailConfigRepository _repository;

        public EmailConfigService(IEmailConfigRepository repository)
        {
            _repository = repository;
        }

        //public async Task<ICommonResponse<bool>> SendEmailAsync(
        //string name, string email, string subject, string message, bool isHtml = false)
        //{
        //    using ICommonResponse<bool> response = new CommonResponse<bool>();
        //    response.TotalCount = 0;

        //    try
        //    {
        //        await _repository.SendEmailAsync(name, email, subject, message, isHtml);

        //        response.Message = "Email sent successfully";
        //        response.Status = "Success";
        //        response.Model = true;
        //        response.TotalCount = 1;
        //    }
        //    catch
        //    {
        //        response.Message = "Failed to send email";
        //        response.Status = "Failure";
        //        response.Model = false;
        //    }

        //    return response;
        //}

        //public async Task<ICommonResponse<int>> InsertEmailLog(
        //    string name, string email, string subject, string message, int sendStatus,
        //    IDbConnection dbConnection, DbTransaction dbTransaction, string errorMessage, bool isHtml = false)
        //{
        //    using ICommonResponse<int> response = new CommonResponse<int>();
        //    response.TotalCount = 0;

        //    try
        //    {
        //        await _repository.InsertEmailLog(
        //            name, email, subject, message, sendStatus,
        //            dbConnection, dbTransaction, errorMessage, isHtml);

        //        response.Message = "Email log inserted successfully";
        //        response.Status = "Success";
        //        response.Model = 1;
        //        response.TotalCount = 1;
        //    }
        //    catch
        //    {
        //        response.Message = "Failed to insert email log";
        //        response.Status = "Failure";
        //        response.Model = 0;
        //    }

        //    return response;
        //}

        //public ICommonResponse<string> GetFilePath(string emailTemplate)
        //{
        //    using ICommonResponse<string> response = new CommonResponse<string>();
        //    response.TotalCount = 0;

        //    try
        //    {
        //        var filePathBuilder = _repository.GetFilePath(emailTemplate);

        //        if (filePathBuilder != null)
        //        {
        //            response.Message = "File path retrieved successfully";
        //            response.Status = "Success";
        //            response.Model = filePathBuilder.ToString();
        //            response.TotalCount = 1;
        //        }
        //        else
        //        {
        //            response.Message = "File path not found";
        //            response.Status = "Failure";
        //        }
        //    }
        //    catch
        //    {
        //        response.Message = "Unable to process";
        //        response.Status = "Failure";
        //    }

        //    return response;
        //}
    }

}
