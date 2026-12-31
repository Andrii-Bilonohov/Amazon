using SharedKernel.Domain;

namespace Order_main.Order.Domain.Events;

public sealed record OrderPlacedDomainEvent(
    Guid OrderId,
    Guid CustomerId,
    DateTime CreatedAt,
    decimal TotalAmount,
    string City,
    string Street,
    string PostOffice,
    IReadOnlyCollection<OrderPlacedDomainEventItem> Items) : DomainEvent;

public sealed record OrderPlacedDomainEventItem(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice);
