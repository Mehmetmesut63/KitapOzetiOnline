// Services/SmtpEmailSender.cs
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace KitapOzetiOnline;

public class SmtpEmailSender : IEmailSender
{
    private readonly EmailOptions _opt;
    public SmtpEmailSender(IOptions<EmailOptions> opt) => _opt = opt.Value;

    public async Task SendAsync(string to, string subject, string htmlBody)
    {
        var smtp = _opt.Smtp;

        using var client = new SmtpClient(smtp.Host, smtp.Port)
        {
            EnableSsl = smtp.EnableSsl,
            Credentials = new NetworkCredential(smtp.User, smtp.Pass)
        };

        using var msg = new MailMessage
        {
            From = new MailAddress(_opt.From),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };

        // 'to' boş/whitespace ise appsettings:Email:To'ya gönder
        msg.To.Add(string.IsNullOrWhiteSpace(to) ? _opt.To : to);

        await client.SendMailAsync(msg);
    }
}
