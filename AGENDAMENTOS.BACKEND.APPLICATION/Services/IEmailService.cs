using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(List<string> toEmails, string subject, string bodyHtml, byte[]? attachment = null, string? attachmentName = null);
    }
}