using System.Text;
using System.Text.Json;
using AutoRent.Model.Messages;
using AutoRent.Services.Messaging;
using RabbitMQ.Client;

namespace AutoRent.Services
{
    public class EmailDispatcher : IEmailDispatcher
    {
        public Task SendAsync(string to, string subject, string body)
        {
            TryPublish(to, subject, body);
            return Task.CompletedTask;
        }

        private static bool TryPublish(string to, string subject, string body)
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = RabbitMqSettings.Host,
                    Port = RabbitMqSettings.Port,
                    UserName = RabbitMqSettings.User,
                    Password = RabbitMqSettings.Password
                };

                using var connection = factory.CreateConnection();
                using var channel = connection.CreateModel();
                channel.QueueDeclare(
                    queue: RabbitMqSettings.EmailQueue,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                var payload = new EmailMessage
                {
                    To = to,
                    Subject = subject,
                    Body = body
                };
                var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));
                var properties = channel.CreateBasicProperties();
                properties.Persistent = true;
                channel.BasicPublish(
                    exchange: string.Empty,
                    routingKey: RabbitMqSettings.EmailQueue,
                    basicProperties: properties,
                    body: bytes);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
