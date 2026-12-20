using Domain.Entities;

namespace Domain.Abstractions;

public sealed record ProductSearchCriteria(IReadOnlyList<string> Terms, Guid? CategoryId, int Page, int PageSize);

public sealed record PagedList<T>(IReadOnlyList<T> Items, int Page, int PageSize, long TotalCount);

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Add(Product product);
    void Update(Product product);

    /// <summary>Лише доступні товари: активні, не видалені, із залишком &gt; 0.</summary>
    Task<IReadOnlyList<Product>> GetAvailableByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);

    /// <summary>Загальний пошук (текст + головна категорія) лише серед доступних товарів.</summary>
    Task<PagedList<Product>> SearchAvailableAsync(ProductSearchCriteria criteria, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> GetPopularAsync(Guid? categoryId, int take, CancellationToken cancellationToken = default);
}
