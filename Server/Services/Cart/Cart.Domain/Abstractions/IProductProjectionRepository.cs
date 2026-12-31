using Cart.Domain.Entities;

namespace Cart.Domain.Abstractions;

public interface IProductProjectionRepository
{
    Task<ProductProjection?> GetByIdAsync(Guid productId, CancellationToken ct = default);
    Task<IReadOnlyDictionary<Guid, ProductProjection>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);

    /// Застарілі події (за UpdatedAtUtc) ігноруються.
    Task UpsertAsync(ProductProjection product, CancellationToken ct = default);
    Task MarkDeletedAsync(Guid productId, DateTime deletedAtUtc, CancellationToken ct = default);
}
