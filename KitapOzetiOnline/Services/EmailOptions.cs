// Services/EmailOptions.cs
namespace KitapOzetiOnline;

public class EmailOptions
{
    public string From { get; set; } = "";     // Gönderen adres (Gmail ise Smtp.User ile aynı olmalı)
    public string To { get; set; } = "";       // Varsayılan alıcı (iletişim formlarında boş bırakırsan buraya gider)
    public SmtpOptions Smtp { get; set; } = new();

    public class SmtpOptions
    {
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587;
        public string User { get; set; } = "";  // Gmail adresin
        public string Pass { get; set; } = "";  // Gmail App Password
        public bool EnableSsl { get; set; } = true;
    }
}

public interface IEmailSender
{
    Task SendAsync(string to, string subject, string htmlBody);
}
