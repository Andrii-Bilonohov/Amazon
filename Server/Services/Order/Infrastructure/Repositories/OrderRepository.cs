using Microsoft.EntityFrameworkCore;
using Order_main.Order.Domain.Abstractions;
using OrderAggregate = Order_main.Order.Domain.Order;

namespace Order_main.Order.Infrastructure;

public sealed class OrderRepository(OrdersDbContext dbContext) : IOrderRepository
{
    public async Task AddAsync(OrderAggregate order, CancellationToken cancellationToken)
    {
        await dbContext.Orders.AddAsync(order, cancellationToken);
    }

    public Task<OrderAggregate?> FindByIdAsync(Guid orderId, CancellationToken cancellationToken) =>
        dbContext.Orders.FirstOrDefaultAsync(order => order.Id == orderId, cancellationToken);

    public async Task<IReadOnlyList<OrderAggregate>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken) =>
        await dbContext.Orders
            .AsNoTracking()
            .Where(order => order.CustomerId == customerId)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync(cancellationToken);
}
