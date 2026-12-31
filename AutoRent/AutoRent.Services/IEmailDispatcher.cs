namespace AutoRent.Services
{
    public interface IEmailDispatcher
    {
        Task SendAsync(string to, string subject, string body);
    }
}
