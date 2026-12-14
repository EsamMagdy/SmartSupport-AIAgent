namespace SmartSupport.Api.Features.Orders;

public sealed class OrderService : IOrderService
{
    private readonly Order[] _orders =
    [
        new(1001, 10, "Pending"),
        new(1002, 20, "Shipped"),
        new(1003, 30, "Delivered"),
        new(1004, 20, "Processing"),
        new(1005, 10, "Cancelled")
    ];

    public Task<Order?> GetByIdAsync(
        int orderId,
        int customerId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var order = _orders.SingleOrDefault(
            order =>
                order.Id == orderId &&
                order.CustomerId == customerId
        );

        return Task.FromResult(order);
    }
}
