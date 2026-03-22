using Account_Data.Entities;
using Account_Repository.Interface;
using System.Data.Common;
using System.Data;
using System.Net.Mail;

namespace Account_Repository.Implementation
{
    public class EmailConfigRepository : IEmailConfigRepository
    {
        //public EmailConfig _emailConfig { get; }
        //public EmailSenderData(IOptions<EmailConfig> emailSettings)
        //{
        //    _emailConfig = emailSettings.Value;
        //}
        //public async Task SendEmailAsync(string name, string email, string subject, string message, bool isHtml = false)
        //{
        //    name = (string.IsNullOrEmpty(name)) ? _emailConfig.DisplayName : name;

        //    var objmessage = new MimeMessage();
        //    objmessage.From.Add(new MailboxAddress(_emailConfig.SmtpUsername, _emailConfig.SmtpUsername));
        //    objmessage.To.Add(new MailboxAddress(name, email));
        //    objmessage.Subject = subject;

        //    var textFormat = isHtml ? TextFormat.Html : TextFormat.Plain;
        //    objmessage.Body = new TextPart(textFormat)
        //    {
        //        Text = message
        //    };

        //    using (var client = new SmtpClient())
        //    {
        //        // Accept all SSL certificates (in case the server supports STARTTLS)
        //        client.ServerCertificateValidationCallback = (s, c, h, e) => true;
        //        await client.ConnectAsync(_emailConfig.SmtpServer, _emailConfig.SmtpPort, false);

        //        // Note: since we don't have an OAuth2 token, disable
        //        // the XOAUTH2 authentication mechanism.
        //        client.AuthenticationMechanisms.Remove("XOAUTH2");

        //        // Note: only needed if the SMTP server requires authentication
        //        await client.AuthenticateAsync(_emailConfig.SmtpUsername, _emailConfig.SmtpPassword);

        //        await client.SendAsync(objmessage);
        //        await client.DisconnectAsync(true);
        //    }


        //}
        //public async Task InsertEmailLog(string name, string email, string subject, string message, int sendStatus, IDbConnection dbConnection, DbTransaction dbTransaction, string errorMessage, bool isHtml = false)
        //{
        //    DynamicParameters param = new();
        //    param.Add("p_Name", name);
        //    param.Add("p_Email", email);
        //    param.Add("p_Subject", subject);
        //    param.Add("p_Mubject", message);
        //    param.Add("p_IsHtml", isHtml);
        //    param.Add("p_SendStatus", sendStatus);
        //    param.Add("p_ErrorMessage", errorMessage);


        //    await dbConnection.ExecuteAsync(@"usp_InsertEmail", param, dbTransaction, commandType: CommandType.StoredProcedure);

        //}
    }

}
