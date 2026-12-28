namespace AutoRent.Services
{
    public interface IPayPalGateway
    {
        Task<PayPalOrderResult> CreateOrderAsync(decimal amount, string currency);
        Task<PayPalCaptureResult> CaptureOrderAsync(string orderId);
        Task<PayPalOrderResult> GetOrderAsync(string orderId);
        Task RefundCaptureAsync(string captureId, decimal amount, string currency);
    }

    public class PayPalOrderResult
    {
        public string OrderId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? ApproveUrl { get; set; }
        public string? CaptureId { get; set; }
        public decimal? Amount { get; set; }
        public string? Currency { get; set; }
    }

    public class PayPalCaptureResult
    {
        public string OrderId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string CaptureId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
    }
}
