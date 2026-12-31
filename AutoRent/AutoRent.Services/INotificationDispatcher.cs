namespace AutoRent.Services
{
    public interface INotificationDispatcher
    {
        Task SendAsync(int userId, string title, string message, string statusLabel);
    }
}
