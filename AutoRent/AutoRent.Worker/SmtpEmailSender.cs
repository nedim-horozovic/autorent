using System.Net;
using System.Net.Mail;

namespace AutoRent.Worker
{
    public class SmtpEmailSender
    {
        public void Send(string to, string subject, string body)
        {
            var host = Environment.GetEnvironmentVariable("SMTP_HOST");
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(to))
            {
                return;
            }

            var port = int.TryParse(Environment.GetEnvironmentVariable("SMTP_PORT"), out var parsedPort)
                ? parsedPort
                : 25;
            var from = Environment.GetEnvironmentVariable("SMTP_FROM") ?? "autorent@autorent.local";
            var user = Environment.GetEnvironmentVariable("SMTP_USER");
            var password = Environment.GetEnvironmentVariable("SMTP_PASSWORD");
            var enableSsl = string.Equals(
                Environment.GetEnvironmentVariable("SMTP_ENABLE_SSL"),
                "true",
                StringComparison.OrdinalIgnoreCase);

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            if (!string.IsNullOrWhiteSpace(user))
            {
                client.Credentials = new NetworkCredential(user, password);
            }

            using var message = new MailMessage(from, to, subject, body);
            client.Send(message);
        }
    }
}
