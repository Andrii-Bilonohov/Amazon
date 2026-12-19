namespace Order_main.Order.Application;

public sealed record OrderPlacedIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    DateTimeOffset CreatedAt,
    decimal TotalAmount,
    string City,
    string Street,
    string PostOffice,
    IReadOnlyCollection<OrderPlacedItem> Items);

public sealed record OrderPlacedItem(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice);
