namespace Order_main.Order.Application;

public sealed record CreateOrderCommand(
    Guid CustomerId,
    string City,
    string Street,
    string PostOffice,
    IReadOnlyCollection<CreateOrderItem> Items);

public sealed record CreateOrderItem(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice);
