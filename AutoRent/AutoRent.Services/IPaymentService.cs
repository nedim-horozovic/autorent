using AutoRent.Model.Responses;

namespace AutoRent.Services
{
    public interface IPaymentService
    {
        Task<PaymentCreateResponse> CreateAsync(int reservationId);
        Task<PaymentResponse> ConfirmAsync(string orderId);
        Task RefundIfPaidAsync(int reservationId);
    }
}
