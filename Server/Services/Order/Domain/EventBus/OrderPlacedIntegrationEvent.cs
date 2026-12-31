using EventBus.Base;

namespace Order_main.Order.Domain.IntegrationEvents;

public sealed record OrderPlacedIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    DateTime CreatedAt,
    decimal TotalAmount,
    string City,
    string Street,
    string PostOffice,
    IReadOnlyCollection<OrderPlacedItem> Items) : IntegrationEvent;

public sealed record OrderPlacedItem(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice);
