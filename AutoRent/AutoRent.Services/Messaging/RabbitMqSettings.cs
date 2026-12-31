namespace AutoRent.Services.Messaging
{
    public static class RabbitMqSettings
    {
        public const string NotificationQueue = "autorent.notifications";
        public const string EmailQueue = "autorent.emails";

        public static string Host =>
            Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost";

        public static int Port =>
            int.TryParse(Environment.GetEnvironmentVariable("RABBITMQ_PORT"), out var port)
                ? port
                : 5672;

        public static string User =>
            Environment.GetEnvironmentVariable("RABBITMQ_USER") ?? "guest";

        public static string Password =>
            Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD") ?? "guest";
    }
}
