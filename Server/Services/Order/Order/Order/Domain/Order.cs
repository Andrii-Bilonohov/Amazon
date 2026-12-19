namespace Order_main.Order.Domain;

public sealed class Order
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

        Id = Guid.NewGuid();
        CustomerId = customerId;
        ShippingAddress = shippingAddress;
        CreatedAt = DateTimeOffset.UtcNow;
        Status = OrderStatus.Pending;
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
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
    }

    public void MarkShipped()
    {
        EnsureStatus(OrderStatus.Paid);
        Status = OrderStatus.Shipped;
    }

    public void Cancel()
    {
        if (Status is not (OrderStatus.Pending or OrderStatus.Paid))
        {
            throw new InvalidOperationException($"An order in status {Status} cannot be cancelled.");
        }

        Status = OrderStatus.Cancelled;
    }

    private void EnsureStatus(OrderStatus expected)
    {
        if (Status != expected)
        {
            throw new InvalidOperationException($"Expected order status {expected}, but was {Status}.");
        }
    }
}
