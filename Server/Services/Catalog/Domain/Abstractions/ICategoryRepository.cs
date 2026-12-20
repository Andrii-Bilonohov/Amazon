using Domain.Entities;
using SharedKernel.Requests;

namespace Domain.Abstractions;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetAllAsync(Request request, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    void Add(Category category);
    void Update(Category category);

    /// <summary>Лише категорії, де є хоча б один доступний товар (активний, не видалений, залишок &gt; 0).</summary>
    Task<IReadOnlyList<Category>> GetWithAvailableProductsAsync(Request request, CancellationToken cancellationToken = default);
    Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);
    Task<bool> HasProductsAsync(Guid categoryId, CancellationToken cancellationToken = default);
}
