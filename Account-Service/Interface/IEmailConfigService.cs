using Account_Data.Entities;
using System.Data.Common;
using System.Data;
using System.Text;
using Account_Service.Models.Dtos;

namespace Account_Service.Interface
{
    public interface IEmailConfigService
    {
        //Task<ICommonResponse<bool>> SendEmailAsync(string name, string email, string subject, string message, bool isHtml = false);

        //Task<ICommonResponse<int>> InsertEmailLog(string name, string email, string subject, string message, int sendStatus,
        //    IDbConnection dbConnection, DbTransaction dbTransaction, string errorMessage, bool isHtml = false);

        //ICommonResponse<string> GetFilePath(string emailTemplate);
    }

}
