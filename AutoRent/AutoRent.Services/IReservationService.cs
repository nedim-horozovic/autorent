using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;

namespace AutoRent.Services
{
    public interface IReservationService
    {
        Task<PageResult<ReservationResponse>> GetAllAsync(ReservationSearch? search);
        Task<List<ReservationResponse>> GetMineAsync();
        Task<ReservationQuoteResponse> GetQuoteAsync(int vehicleId, DateTime startAt, DateTime endAt);
        Task<ReservationResponse> CreateAsync(ReservationInsertRequest request);
        Task<ReservationResponse> GetByIdAsync(int id);
        Task<ReservationResponse> ConfirmAsync(int id);
        Task<ReservationResponse> RejectAsync(int id, ReservationRejectRequest request);
        Task<ReservationResponse> CancelAsync(int id, ReservationCancelRequest request);
        Task<ReservationResponse> PickUpAsync(int id);
        Task<ReservationResponse> CompleteAsync(int id);
    }
}
