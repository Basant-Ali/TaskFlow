using System.Net;
using System.Net.Mail;

namespace PL.Services 
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string htmlMessage);
    }

    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _config;
        public EmailSender(IConfiguration config) => _config = config;

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var host = _config["MailSettings:Host"];
            var port = int.Parse(_config["MailSettings:Port"]);
            var authEmail = _config["MailSettings:AuthEmail"];
            var authPassword = _config["MailSettings:AuthPassword"];

            var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(authEmail, authPassword),
                EnableSsl = true
            };

            return client.SendMailAsync(
                new MailMessage("no-reply@taskflow.com", email, subject, htmlMessage) { IsBodyHtml = true }
            );
        }
    }
}