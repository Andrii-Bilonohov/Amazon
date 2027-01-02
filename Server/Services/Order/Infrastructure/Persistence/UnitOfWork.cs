using Order_main.Order.Domain.Abstractions;

namespace Order_main.Order.Infrastructure;

public sealed class UnitOfWork(OrdersDbContext dbContext, IOrderRepository orders) : IUnitOfWork
{
    public IOrderRepository Orders { get; } = orders ?? throw new ArgumentNullException(nameof(orders));

    public Task<int> CommitAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
