using OrderAggregate = Order_main.Order.Domain.Order;

namespace Order_main.Order.Application;

public interface IOrderRepository
{
    Task AddAsync(OrderAggregate order, CancellationToken cancellationToken);
    Task<OrderAggregate?> FindByIdAsync(Guid orderId, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderAggregate>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public interface IIntegrationEventBus
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken)
        where TEvent : class;
}
