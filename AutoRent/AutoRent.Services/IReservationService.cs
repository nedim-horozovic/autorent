using AutoRent.Model.Requests;
using AutoRent.Model.Responses;

namespace AutoRent.Services
{
    public interface IReservationService
    {
        Task<ReservationResponse> CreateAsync(ReservationInsertRequest request);
        Task<ReservationResponse> GetByIdAsync(int id);
    }
}
