namespace Domain.Abstractions;

public interface IUnitOfWork
{
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }
    IInventoryRepository Inventory { get; }
    Task<int> CommitAsync(CancellationToken cancellationToken = default);
}
