using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using nt106.r12_vn_emai_app.models;

namespace nt106.r12_vn_emai_app.services;

public sealed class GmailEmailSender
{
    private const string SmtpHost = "smtp.gmail.com";
    private const int SmtpPort = 465;

    public async Task VerifyCredentialsAsync(string email, string appPassword, CancellationToken cancellationToken)
    {
        using var client = await ConnectAndAuthenticateAsync(email, appPassword, cancellationToken).ConfigureAwait(false);
        await client.DisconnectAsync(true, cancellationToken).ConfigureAwait(false);
    }

    public async Task SendAsync(EmailMessage email, string appPassword, CancellationToken cancellationToken)
    {
        using var message = await BuildMimeMessageAsync(email, cancellationToken).ConfigureAwait(false);
        using var client = await ConnectAndAuthenticateAsync(email.Sender, appPassword, cancellationToken).ConfigureAwait(false);
        await client.SendAsync(message, cancellationToken).ConfigureAwait(false);
        await client.DisconnectAsync(true, cancellationToken).ConfigureAwait(false);
    }

    internal static async Task<MimeMessage> BuildMimeMessageAsync(EmailMessage email, CancellationToken cancellationToken)
    {
        var message = new MimeMessage();
        try
        {
            message.From.Add(MailboxAddress.Parse(email.Sender));
            foreach (var recipient in email.Recipients)
            {
                message.To.Add(MailboxAddress.Parse(recipient));
            }

            message.Subject = email.Subject;
            var body = new BodyBuilder { TextBody = email.Body };
            foreach (var path in email.AttachmentPaths)
            {
                await body.Attachments.AddAsync(path, cancellationToken).ConfigureAwait(false);
            }

            message.Body = body.ToMessageBody();
            return message;
        }
        catch
        {
            message.Dispose();
            throw;
        }
    }

    private static async Task<SmtpClient> ConnectAndAuthenticateAsync(
        string email,
        string appPassword,
        CancellationToken cancellationToken)
    {
        var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.SslOnConnect, cancellationToken).ConfigureAwait(false);
            await client.AuthenticateAsync(email, appPassword, cancellationToken).ConfigureAwait(false);
            return client;
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }
}
