using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;

namespace AutoRent.Services;

public interface IOrderService : IBaseReadService<OrderResponse, OrderSearchObject>
{
    Task<OrderResponse> CheckoutAsync(CheckoutRequest request);
}
