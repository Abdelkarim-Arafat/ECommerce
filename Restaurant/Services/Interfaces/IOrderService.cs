using ECommerce.Contracts.Order;

namespace ECommerce.Services.Interfaces;

public interface IOrderService
{
    Task<Result> CancelledAsync(int orderId, CancellationToken cancellationToken);
    Task<Result<OrderResponse>> GetOrderAsync(int orderId, CancellationToken cancellationToken);
    Task<Result> CreateOrderAsync(string userId, OrderRequest request, CancellationToken cancellationToken);
    Task ClearCancelledOrdersAsync();
}
