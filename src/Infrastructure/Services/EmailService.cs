using System.Collections.ObjectModel;
using System.Net.Mail;
using Duende.IdentityServer.Extensions;
using ERP.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Infrastructure.Services;

public class SmtpEmailService : IEmailService
{
    private readonly SmtpClient smtpClient;

    public SmtpEmailService(SmtpClient smtpClient)
    {
        this.smtpClient = smtpClient;
    }

    public async Task<bool> SendEmailAsync(string receiverEmail, string subject, string body, Collection<FileStreamResult> attachments, bool isBodyHtml = false)
    {
        var mailMessage = new MailMessage
        {
            Subject = subject,
            Body = body,
            From = new MailAddress(receiverEmail),
            IsBodyHtml = isBodyHtml,
        };

        mailMessage.To.Add(receiverEmail);

        if (!attachments.IsNullOrEmpty())
        {
            foreach (var attachment in attachments)
            {
                mailMessage.Attachments.Add(new System.Net.Mail.Attachment(
                    attachment.FileStream,
                    attachment.FileDownloadName,
                    attachment.ContentType));
            }
        }

        try
        {
            await smtpClient.SendMailAsync(mailMessage);
            return true;
        }
        catch (Exception e)
        {
            return false;
        }
    }
}
