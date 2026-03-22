using Account_Data.Entities;
using System.Data.Common;
using System.Data;

namespace Account_Repository.Interface
{
    public interface IEmailConfigRepository
    {
        //Task SendEmailAsync(string name, string email, string subject, string message, bool isHtml = false);
        //Task InsertEmailLog(string name, string email, string subject, string message, int sendStatus, IDbConnection dbConnection, DbTransaction dbTransaction, string errorMessage, bool isHtml = false);
    }

}
