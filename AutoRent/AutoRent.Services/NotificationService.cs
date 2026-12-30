using AutoRent.Model.Exceptions;
using AutoRent.Model.Responses;
using AutoRent.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Services
{
    public class NotificationService : INotificationService
    {
        private readonly AutoRentDbContext _dbContext;
        private readonly IAuthenticatedUserAccessor _userAccessor;

        public NotificationService(
            AutoRentDbContext dbContext,
            IAuthenticatedUserAccessor userAccessor)
        {
            _dbContext = dbContext;
            _userAccessor = userAccessor;
        }

        public async Task<List<NotificationResponse>> GetMineAsync()
        {
            var userId = RequireUserId();
            var items = await _dbContext.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ThenByDescending(n => n.Id)
                .ToListAsync();

            return items.Select(Map).ToList();
        }

        public async Task<NotificationResponse> MarkReadAsync(int id)
        {
            var userId = RequireUserId();
            var notification = await _dbContext.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

            if (notification == null)
            {
                throw new KeyNotFoundException($"Notification with id {id} not found.");
            }

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                await _dbContext.SaveChangesAsync();
            }

            return Map(notification);
        }

        public async Task CreateAsync(int userId, string title, string message, string statusLabel)
        {
            _dbContext.Notifications.Add(new Notification
            {
                UserId = userId,
                Title = TrimTo(title, 150),
                Message = TrimTo(message, 500),
                StatusLabel = TrimTo(statusLabel, 40),
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync();
        }

        private int RequireUserId()
        {
            var userId = _userAccessor.GetUserId();
            if (!userId.HasValue)
            {
                throw new ClinetException("User is not authenticated.");
            }

            return userId.Value;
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

        private static NotificationResponse Map(Notification notification)
        {
            return new NotificationResponse
            {
                Id = notification.Id,
                Title = notification.Title,
                Message = notification.Message,
                StatusLabel = notification.StatusLabel,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt
            };
        }
    }
}
