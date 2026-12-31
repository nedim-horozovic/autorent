using System.Text;
using System.Text.Json;
using AutoRent.Model.Messages;
using AutoRent.Services.Database;
using AutoRent.Services.Messaging;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace AutoRent.Worker
{
    public class NotificationWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<NotificationWorker> _logger;

        public NotificationWorker(
            IServiceScopeFactory scopeFactory,
            ILogger<NotificationWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ConsumeAsync(stoppingToken);
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogWarning(ex, "RabbitMQ connection failed. Retrying.");
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
            }
        }

        private async Task ConsumeAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = RabbitMqSettings.Host,
                Port = RabbitMqSettings.Port,
                UserName = RabbitMqSettings.User,
                Password = RabbitMqSettings.Password,
                DispatchConsumersAsync = true
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();
            channel.QueueDeclare(
                queue: RabbitMqSettings.NotificationQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);
            channel.BasicQos(0, 1, false);

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.Received += async (_, args) =>
            {
                try
                {
                    var json = Encoding.UTF8.GetString(args.Body.ToArray());
                    var message = JsonSerializer.Deserialize<NotificationMessage>(json);
                    if (message == null)
                    {
                        channel.BasicAck(args.DeliveryTag, false);
                        return;
                    }

                    await SaveNotificationAsync(message, stoppingToken);
                    _logger.LogInformation(
                        "Created notification for user {UserId}: {Title}",
                        message.UserId,
                        message.Title);
                    channel.BasicAck(args.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Notification message could not be processed.");
                    channel.BasicNack(args.DeliveryTag, false, true);
                }
            };

            channel.BasicConsume(
                queue: RabbitMqSettings.NotificationQueue,
                autoAck: false,
                consumer: consumer);

            _logger.LogInformation("Worker is waiting for notification messages.");
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task SaveNotificationAsync(
            NotificationMessage message,
            CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AutoRentDbContext>();
            dbContext.Notifications.Add(new Notification
            {
                UserId = message.UserId,
                Title = TrimTo(message.Title, 150),
                Message = TrimTo(message.Message, 500),
                StatusLabel = TrimTo(message.StatusLabel, 40),
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync(stoppingToken);
        }

        private static string TrimTo(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var trimmed = value.Trim();
            return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength];
        }
    }
}
