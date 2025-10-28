using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using RestaurantSystem.Email.API.Classes;

namespace RestaurantSystem.Email.API.Services
{
    public class MailerService(IOptions<SMTPSettings> smptSettings) : IMailerService
    {
        public async Task Send(string subject, string body, string to)
        {
            try
            {
                //MimeMessage - a class from Mimekit\
                if (string.IsNullOrWhiteSpace(to) || !to.Contains("@"))
                {
                    throw new ArgumentException("Invalid email address", nameof(to));
                }

                MimeMessage email_Message = new();
                MailboxAddress email_From = new(address: smptSettings.Value.UserName, name: "Res System");
                email_Message.From.Add(email_From);
                MailboxAddress email_To = new("Andraw", to);
                email_Message.To.Add(email_To);
                email_Message.Subject = subject;
                BodyBuilder emailBodyBuilder = new()
                {
                    HtmlBody = body
                };
                email_Message.Body = emailBodyBuilder.ToMessageBody();
                //this is the SmtpClient class from the Mailkit.Net.Smtp namespace, not the System.Net.Mail one
                SmtpClient MailClient = new();
                await MailClient.ConnectAsync(smptSettings.Value.Host, smptSettings.Value.Port, MailKit.Security.SecureSocketOptions.StartTls);
                await MailClient.AuthenticateAsync(smptSettings.Value.UserName, smptSettings.Value.Password);
                await MailClient.SendAsync(email_Message);
                MailClient.Disconnect(true);
                MailClient.Dispose();
            }
            catch (Exception)
            {
                // Exception Details
                throw;
            }
        }
    }
}