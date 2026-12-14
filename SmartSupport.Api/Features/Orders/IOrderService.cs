namespace SmartSupport.Api.Features.Orders;

public interface IOrderService
{
    Task<Order?> GetByIdAsync(
        int orderId,
        int customerId,
        CancellationToken cancellationToken = default);
}
