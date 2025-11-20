using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using RealEstate.Domain.Entities;
using System.Net;
using System.Net.Mail;

namespace RealEstate.Application.Services
{
    public class EmailSender : IEmailSender
    {
        //private readonly IConfiguration _configuration;
        private readonly SmtpSettings _settings;

        public EmailSender(IOptions<SmtpSettings> options)
        {
            _settings = options.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            using var client = new SmtpClient(_settings.Host, _settings.Port)
            {
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl = false
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                Subject = subject,
                Body = htmlMessage,
                IsBodyHtml = true
            };

            mailMessage.To.Add(email);

            await client.SendMailAsync(mailMessage);
            //var smtp = _configuration.GetSection("SmtpSettings");
            //var host = smtp["Host"];
            //var port = int.Parse(smtp["Port"] ?? "587");
            //var user = smtp["Username"];
            //var pass = smtp["Password"];
            //var from = smtp["SenderEmail"] ?? user;
            //var senderName = smtp["SenderName"];

            //if (string.IsNullOrEmpty(from))
            //    throw new InvalidOperationException("SmtpSettings:SenderEmail is not configured");

            //using var msg = new MailMessage()
            //{
            //    From = new MailAddress(from, senderName),
            //    Subject = subject,
            //    Body = htmlMessage,
            //    IsBodyHtml = true
            //};
            //msg.To.Add(email);

            //using var client = new SmtpClient(host, port)
            //{
            //    Credentials = new NetworkCredential(user, pass),
            //    EnableSsl = true
            //};

            //await client.SendMailAsync(msg);

        }
    }
}
