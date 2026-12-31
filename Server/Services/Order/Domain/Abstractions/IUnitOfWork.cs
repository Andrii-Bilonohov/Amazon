namespace Order_main.Order.Domain.Abstractions;

public interface IUnitOfWork
{
    IOrderRepository Orders { get; }
    Task<int> CommitAsync(CancellationToken cancellationToken = default);
}
