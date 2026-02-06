using System.Collections.ObjectModel;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Application.Common.Interfaces;

public interface IEmailService
{
    Task<bool> SendEmailAsync(string receiverEmail, string subject, string body, Collection<FileStreamResult> attachments, bool isBodyHtml = false);
}
