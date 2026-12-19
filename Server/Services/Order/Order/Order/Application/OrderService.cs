using FluentValidation;
using Order_main.Order.Domain;
using OrderAggregate = Order_main.Order.Domain.Order;
using OrderStatus = Order_main.Order.Domain.OrderStatus;

namespace Order_main.Order.Application;

public sealed class OrderService(
    IOrderRepository repository,
    IIntegrationEventBus eventBus,
    IValidator<CreateOrderCommand> validator)
{
    public async Task<OrderAggregate> CreateAsync(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var items = command.Items.Select(item => new OrderItem(
            item.ProductId,
            item.ProductName,
            item.Quantity,
            item.UnitPrice));
        var order = OrderAggregate.Create(
            command.CustomerId,
            new Address(command.City, command.Street, command.PostOffice),
            items);

        await repository.AddAsync(order, cancellationToken);

        var integrationEvent = new OrderPlacedIntegrationEvent(
            order.Id,
            order.CustomerId,
            order.CreatedAt,
            order.TotalAmount,
            order.ShippingAddress.City,
            order.ShippingAddress.Street,
            order.ShippingAddress.PostOffice,
            order.Items.Select(item => new OrderPlacedItem(
                item.ProductId,
                item.ProductName,
                item.Quantity,
                item.UnitPrice)).ToArray());

        await eventBus.PublishAsync(integrationEvent, cancellationToken);
        return order;
    }

    public Task<IReadOnlyList<OrderAggregate>> GetCustomerHistoryAsync(Guid customerId, CancellationToken cancellationToken) =>
        repository.GetByCustomerIdAsync(customerId, cancellationToken);

    public async Task<OrderAggregate> ChangeStatusAsync(
        Guid orderId,
        OrderStatus status,
        CancellationToken cancellationToken)
    {
        var order = await repository.FindByIdAsync(orderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{orderId}' was not found.");

        switch (status)
        {
            case OrderStatus.Paid:
                order.MarkPaid();
                break;
            case OrderStatus.Shipped:
                order.MarkShipped();
                break;
            case OrderStatus.Cancelled:
                order.Cancel();
                break;
            default:
                throw new InvalidOperationException("Order status cannot be set to Pending.");
        }

        await repository.SaveChangesAsync(cancellationToken);
        return order;
    }

    public async Task HandlePaymentSucceededAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await repository.FindByIdAsync(orderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{orderId}' was not found.");
        if (order.Status is OrderStatus.Paid or OrderStatus.Shipped)
        {
            return;
        }

        order.MarkPaid();
        await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task HandlePaymentFailedAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await repository.FindByIdAsync(orderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{orderId}' was not found.");
        if (order.Status == OrderStatus.Cancelled)
        {
            return;
        }

        order.Cancel();
        await repository.SaveChangesAsync(cancellationToken);
    }
}
