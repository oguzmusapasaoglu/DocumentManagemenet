using MailKit.Net.Smtp;
using MailKit.Security;

using Microsoft.Extensions.Configuration;

using MimeKit;
using Microsoft.Extensions.Logging;
using DocumentManagemenet.Core.Common.Configuration;
using DocumentManagemenet.Core.Common.Extensions.Helper;
using DocumentManagemenet.Core.Common.Extensions.Interfaces;
using DocumentManagemenet.Core.Common.Extensions.Models;

namespace DocumentManagemenet.Core.Common.Extensions.Extensions;

public class SystemEmailSenderExtensions : ISystemEmailSenderExtensions
{
    private readonly ILogger<SystemEmailSenderExtensions> _logger;
    private readonly EmailConfiguration emailConfig;
    public SystemEmailSenderExtensions(IConfiguration configuration)
    {
        emailConfig = ConfigurationHelper.GetConfig<EmailConfiguration>("EmailConfiguration");
    }

    public async Task<bool> SendSystemEmail(SystemMailSenderModel emailData, CancellationToken ct)
    {
        try
        {
            var mm = new MimeMessage();
            mm.From.Add(new MailboxAddress(emailConfig.SenderName, emailConfig.SenderAddress));
            mm.To.Add(new MailboxAddress(emailData.EmailToName, emailData.EmailTo));
            mm.Subject = emailData.EmailSubject;
            mm.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = emailData.EmailBody };

            var emailBodyBuilder = new BodyBuilder();
            emailBodyBuilder.TextBody = emailData.EmailBody;
            mm.Body = emailBodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                if (emailConfig.EnableImplicitTls)
                    await client.ConnectAsync(emailConfig.Host, emailConfig.Port, SecureSocketOptions.SslOnConnect, ct);
                else
                    await client.ConnectAsync(emailConfig.Host, emailConfig.Port, SecureSocketOptions.StartTls, ct);
                await client.AuthenticateAsync(emailConfig.Username, emailConfig.Password, ct);
                await client.SendAsync(mm, ct);
                await client.DisconnectAsync(true, ct);
            }
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "System email send failed. To={To}, Subject={Subject}", emailData.EmailTo, emailData.EmailSubject);
            return false;
        }
    }
}