namespace AutoRent.Model.Responses
{
    public class PaymentCreateResponse
    {
        public int ReservationId { get; set; }
        public string OrderId { get; set; } = string.Empty;
        public string ApproveUrl { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
