using Order_main.Order.Domain.Events;
using Order_main.Order.Domain.IntegrationEvents;
using Persistence;
using SharedKernel.Domain;

namespace Order_main.Order.Infrastructure;

public sealed class OrderIntegrationEventMapper : IIntegrationEventMapper
{
    public object? Map(IDomainEvent domainEvent) => domainEvent switch
    {
        OrderPlacedDomainEvent e => new OrderPlacedIntegrationEvent(
            e.OrderId,
            e.CustomerId,
            e.CreatedAt,
            e.TotalAmount,
            e.City,
            e.Street,
            e.PostOffice,
            e.Items.Select(item => new OrderPlacedItem(
                item.ProductId,
                item.ProductName,
                item.Quantity,
                item.UnitPrice)).ToArray())
        {
            EventId = e.EventId,
            OccurredOn = e.OccurredOn
        },
        _ => throw new InvalidOperationException(
            $"No integration event mapping exists for domain event '{domainEvent.GetType().Name}'.")
    };
}
