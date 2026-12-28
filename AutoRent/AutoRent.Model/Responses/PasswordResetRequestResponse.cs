namespace AutoRent.Model.Responses
{
    public class PasswordResetRequestResponse
    {
        public string Message { get; set; } = string.Empty;
        public string? ResetToken { get; set; }
    }
}
