using AutoRent.Model.Responses;

namespace AutoRent.Services
{
    public interface INotificationService
    {
        Task<List<NotificationResponse>> GetMineAsync();
        Task<NotificationResponse> MarkReadAsync(int id);
        Task CreateAsync(int userId, string title, string message, string statusLabel);
    }
}
