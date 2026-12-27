using AutoRent.Model.Requests;
using AutoRent.Model.Responses;

namespace AutoRent.Services
{
    public interface IReservationService
    {
        Task<ReservationResponse> CreateAsync(ReservationInsertRequest request);
        Task<ReservationResponse> GetByIdAsync(int id);
        Task<ReservationResponse> ConfirmAsync(int id);
        Task<ReservationResponse> RejectAsync(int id, ReservationRejectRequest request);
        Task<ReservationResponse> CancelAsync(int id, ReservationCancelRequest request);
        Task<ReservationResponse> PickUpAsync(int id);
        Task<ReservationResponse> CompleteAsync(int id);
    }
}
