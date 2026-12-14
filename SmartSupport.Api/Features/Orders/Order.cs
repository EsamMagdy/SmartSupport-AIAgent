namespace SmartSupport.Api.Features.Orders;

public sealed record Order(
    int Id,
    int CustomerId,
    string Status
);
