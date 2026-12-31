using System.Text;
using System.Text.Json;
using AutoRent.Model.Messages;
using AutoRent.Services.Messaging;
using RabbitMQ.Client;

namespace AutoRent.Services
{
    public class NotificationDispatcher : INotificationDispatcher
    {
        private readonly INotificationService _notificationService;

        public NotificationDispatcher(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task SendAsync(int userId, string title, string message, string statusLabel)
        {
            if (TryPublish(userId, title, message, statusLabel))
            {
                return;
            }

            await _notificationService.CreateAsync(userId, title, message, statusLabel);
        }

        private static bool TryPublish(int userId, string title, string message, string statusLabel)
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
                    queue: RabbitMqSettings.NotificationQueue,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                var payload = new NotificationMessage
                {
                    UserId = userId,
                    Title = title,
                    Message = message,
                    StatusLabel = statusLabel
                };
                var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));
                var properties = channel.CreateBasicProperties();
                properties.Persistent = true;
                channel.BasicPublish(
                    exchange: string.Empty,
                    routingKey: RabbitMqSettings.NotificationQueue,
                    basicProperties: properties,
                    body: body);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
