using System;
using System.Collections.Generic;
using System.Linq;
using MailKit.Net.Smtp;
using MailKit.Security;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using MimeKit;
using Microsoft.Extensions.Options;
using AGENDAMENTOS.BACKEND.INFRA.EmailSenttings;

namespace AGENDAMENTOS.BACKEND.INFRA.Email
{
    public class SmtpEmailService : IEmailService
    {
        private readonly EmailSettings _senttings;
        public SmtpEmailService(IOptions<EmailSettings> options)
        {
            _senttings = options.Value;
        }

        public async Task SendEmailAsync(List<string> toEmails, string subject, string bodyHtml, byte[]? attachment = null, string? attachmentName = null)
        {

            var email = new MimeMessage();

            
            email.From.Add(MailboxAddress.Parse(_senttings.From));

            
            foreach (var to in toEmails)
            {
                email.To.Add(MailboxAddress.Parse(to));
            }

            
            email.Subject = subject;

            
            var builder = new BodyBuilder
            {
                HtmlBody = bodyHtml
            };

            if (attachment != null && !string.IsNullOrEmpty(attachmentName))
            {
                builder.Attachments.Add(attachmentName, attachment);
            }

            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_senttings.Host, _senttings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_senttings.Username, _senttings.Password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}