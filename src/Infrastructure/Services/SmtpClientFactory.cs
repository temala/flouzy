using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;

namespace ERP.Infrastructure.Services;
public class SmtpClientFactory
{
    private readonly IConfiguration configuration;

    public SmtpClientFactory(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    public SmtpClient CreateClient()
    {
        var smtpServer = configuration["SmtpServer"];
        var port = int.Parse(configuration["Port"]!);
        var username = configuration["Username"];
        var password = configuration["Password"];
        var enableSsl = bool.Parse(configuration["EnableSsl"]!);

        var smtpClient = new SmtpClient(smtpServer)
        {
            Port = port,
            Credentials = new NetworkCredential(username, password),
            EnableSsl = enableSsl
        };

        return smtpClient;
    }
}
