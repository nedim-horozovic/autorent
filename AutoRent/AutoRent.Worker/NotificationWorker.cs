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
        private readonly SmtpEmailSender _emailSender;

        public NotificationWorker(
            IServiceScopeFactory scopeFactory,
            ILogger<NotificationWorker> logger,
            SmtpEmailSender emailSender)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _emailSender = emailSender;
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
            channel.QueueDeclare(
                queue: RabbitMqSettings.EmailQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);
            channel.BasicQos(0, 1, false);

            var notificationConsumer = new AsyncEventingBasicConsumer(channel);
            notificationConsumer.Received += async (_, args) =>
            {
                await HandleAsync(channel, args, stoppingToken, async json =>
                {
                    var message = JsonSerializer.Deserialize<NotificationMessage>(json);
                    if (message == null)
                    {
                        return;
                    }

                    await SaveNotificationAsync(message, stoppingToken);
                    await SendStatusEmailAsync(message, stoppingToken);
                    _logger.LogInformation(
                        "Created notification for user {UserId}: {Title}",
                        message.UserId,
                        message.Title);
                });
            };

            var emailConsumer = new AsyncEventingBasicConsumer(channel);
            emailConsumer.Received += async (_, args) =>
            {
                await HandleAsync(channel, args, stoppingToken, json =>
                {
                    var message = JsonSerializer.Deserialize<EmailMessage>(json);
                    if (message != null)
                    {
                        _emailSender.Send(message.To, message.Subject, message.Body);
                        _logger.LogInformation("Sent email to {Email}: {Subject}", message.To, message.Subject);
                    }

                    return Task.CompletedTask;
                });
            };

            channel.BasicConsume(
                queue: RabbitMqSettings.NotificationQueue,
                autoAck: false,
                consumer: notificationConsumer);
            channel.BasicConsume(
                queue: RabbitMqSettings.EmailQueue,
                autoAck: false,
                consumer: emailConsumer);

            _logger.LogInformation("Worker is waiting for notification and email messages.");
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task HandleAsync(
            IModel channel,
            BasicDeliverEventArgs args,
            CancellationToken stoppingToken,
            Func<string, Task> handler)
        {
            try
            {
                var json = Encoding.UTF8.GetString(args.Body.ToArray());
                await handler(json);
                channel.BasicAck(args.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Message could not be processed.");
                channel.BasicNack(args.DeliveryTag, false, true);
            }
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

        private async Task SendStatusEmailAsync(
            NotificationMessage message,
            CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AutoRentDbContext>();
            var email = await dbContext.Users
                .AsNoTracking()
                .Where(u => u.Id == message.UserId)
                .Select(u => u.Email)
                .FirstOrDefaultAsync(stoppingToken);

            if (string.IsNullOrWhiteSpace(email))
            {
                return;
            }

            _emailSender.Send(email, message.Title, message.Message);
            _logger.LogInformation("Sent status email to {Email}: {Title}", email, message.Title);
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
