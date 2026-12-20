using Domain.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Requests;

namespace Infrastructure.Repositories;

public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
{
    public CategoryRepository(CatalogContext context) : base(context) { }

    public async Task<IReadOnlyList<Category>> GetWithAvailableProductsAsync(
        Request request, CancellationToken cancellationToken = default)
    {
        // глобальний фільтр IsDeleted діє і в підзапиті по Products
        return await DbSet
            .AsNoTracking()
            .Where(c => Context.Products.Any(p => p.CategoryId == c.Id && p.IsActive && p.Stock > 0))
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Skip(request.Offset)
            .Take(request.Limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(c => c.Slug == slug, cancellationToken);
    }

    public async Task<bool> HasProductsAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await Context.Products.AnyAsync(p => p.CategoryId == categoryId, cancellationToken);
    }
}
