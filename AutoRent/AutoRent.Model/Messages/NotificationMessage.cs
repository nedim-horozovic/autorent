namespace AutoRent.Model.Messages
{
    public class NotificationMessage
    {
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string StatusLabel { get; set; } = string.Empty;
    }
}
