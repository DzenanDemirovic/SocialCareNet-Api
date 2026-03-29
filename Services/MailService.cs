using Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.Extensions.Options;
using Service.Abstractions;

namespace Services
{
    public class MailService(IOptions<MailSettings> mailSettings):IMailService
    {
        private readonly MailSettings _mailSettings = mailSettings.Value;

        public async Task SendEmailAsync(MailDto mail)
        {
            var smtpClient = new SmtpClient(_mailSettings.SmtpHost)
            {
                Port = _mailSettings.SmtpPort,
                Credentials = new NetworkCredential(_mailSettings.Mail, _mailSettings.Password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_mailSettings.Mail),
                Subject = mail.Subject,
                Body = mail.Body,
                IsBodyHtml = mail.IsBodyHtml,
            };
            mailMessage.To.Add(mail.ToEmail);

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
