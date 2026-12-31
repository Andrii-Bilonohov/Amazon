using SharedKernel.Domain;
using Order_main.Order.Domain.Events;

namespace Order_main.Order.Domain;

public sealed class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = [];

    private Order()
    {
    }

    private Order(Guid customerId, Address shippingAddress, IEnumerable<OrderItem> items)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Customer ID cannot be empty.", nameof(customerId));
        }

        ArgumentNullException.ThrowIfNull(shippingAddress);
        ArgumentNullException.ThrowIfNull(items);
        _items.AddRange(items);
        if (_items.Count == 0)
        {
            throw new ArgumentException("An order must contain at least one item.", nameof(items));
        }

        CustomerId = customerId;
        ShippingAddress = shippingAddress;
        Status = OrderStatus.Pending;
        Raise(new OrderPlacedDomainEvent(
            Id,
            CustomerId,
            CreatedAt,
            TotalAmount,
            ShippingAddress.City,
            ShippingAddress.Street,
            ShippingAddress.PostOffice,
            _items.Select(item => new OrderPlacedDomainEventItem(
                item.ProductId,
                item.ProductName,
                item.Quantity,
                item.UnitPrice)).ToArray()));
    }

    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Address ShippingAddress { get; private set; } = null!;
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal TotalAmount => _items.Sum(item => item.LineTotal);

    public static Order Create(Guid customerId, Address shippingAddress, IEnumerable<OrderItem> items) =>
        new(customerId, shippingAddress, items);

    public void MarkPaid()
    {
        EnsureStatus(OrderStatus.Pending);
        Status = OrderStatus.Paid;
        Touch();
    }

    public void MarkShipped()
    {
        EnsureStatus(OrderStatus.Paid);
        Status = OrderStatus.Shipped;
        Touch();
    }

    public void Cancel()
    {
        if (Status is not (OrderStatus.Pending or OrderStatus.Paid))
        {
            throw new InvalidOperationException($"An order in status {Status} cannot be cancelled.");
        }

        Status = OrderStatus.Cancelled;
        Touch();
    }

    private void EnsureStatus(OrderStatus expected)
    {
        if (Status != expected)
        {
            throw new InvalidOperationException($"Expected order status {expected}, but was {Status}.");
        }
    }
}
