using FluentValidation;
using Order_main.Order.Domain;
using Order_main.Order.Domain.Abstractions;
using OrderAggregate = Order_main.Order.Domain.Order;
using OrderStatus = Order_main.Order.Domain.OrderStatus;

namespace Order_main.Order.Application;

public sealed class OrderService(
    IUnitOfWork unitOfWork,
    IValidator<CreateOrderCommand> validator)
{
    public async Task<OrderAggregate> CreateAsync(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var items = command.Items.Select(item => OrderItem.Create(
            item.ProductId,
            item.ProductName,
            item.Quantity,
            item.UnitPrice));
        var order = OrderAggregate.Create(
            command.CustomerId,
            new Address(command.City, command.Street, command.PostOffice),
            items);

        await unitOfWork.Orders.AddAsync(order, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
        return order;
    }

    public Task<IReadOnlyList<OrderAggregate>> GetCustomerHistoryAsync(Guid customerId, CancellationToken cancellationToken) =>
        unitOfWork.Orders.GetByCustomerIdAsync(customerId, cancellationToken);

    public async Task<OrderAggregate> ChangeStatusAsync(
        Guid orderId,
        OrderStatus status,
        CancellationToken cancellationToken)
    {
        var order = await unitOfWork.Orders.FindByIdAsync(orderId, cancellationToken)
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

        await unitOfWork.CommitAsync(cancellationToken);
        return order;
    }

    public async Task HandlePaymentSucceededAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await unitOfWork.Orders.FindByIdAsync(orderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{orderId}' was not found.");
        if (order.Status is OrderStatus.Paid or OrderStatus.Shipped)
        {
            return;
        }

        order.MarkPaid();
        await unitOfWork.CommitAsync(cancellationToken);
    }

    public async Task HandlePaymentFailedAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await unitOfWork.Orders.FindByIdAsync(orderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Order '{orderId}' was not found.");
        if (order.Status == OrderStatus.Cancelled)
        {
            return;
        }

        order.Cancel();
        await unitOfWork.CommitAsync(cancellationToken);
    }
}
