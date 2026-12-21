using Domain.Abstractions;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository : BaseRepository<Product>, IProductRepository
{
    private const string Esc = "\\";

    public ProductRepository(CatalogContext context) : base(context) { }

    /// <summary>Те, що бачить покупець (видалені відсікає глобальний query filter).</summary>
    private IQueryable<Product> Available() => DbSet.Where(p => p.IsActive && p.Stock > 0);

    public async Task<IReadOnlyList<Product>> GetAvailableByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
    {
        var list = ids.ToList();
        return await Available().AsNoTracking().Where(p => list.Contains(p.Id)).ToListAsync(cancellationToken);
    }

    public async Task<PagedList<Product>> SearchAvailableAsync(
        ProductSearchCriteria criteria, CancellationToken cancellationToken = default)
    {
        var query = Available().AsNoTracking();

        foreach (var term in criteria.Terms) // кожне слово має збігтися в назві або ключових словах (AND)
        {
            var pattern = $"%{EscapeLike(term)}%";
            query = query.Where(p => EF.Functions.ILike(p.Name, pattern, Esc)
                                     || (p.Keywords != null && EF.Functions.ILike(p.Keywords, pattern, Esc)));
        }

        if (criteria.CategoryId is { } categoryId)
            query = query.Where(p => p.CategoryId == categoryId);

        var total = await query.LongCountAsync(cancellationToken);

        IOrderedQueryable<Product> ordered;
        if (criteria.Terms.Count > 0)
        {
            var first = $"%{EscapeLike(criteria.Terms[0])}%"; // спочатку збіг першого слова в назві
            ordered = query.OrderByDescending(p => EF.Functions.ILike(p.Name, first, Esc))
                           .ThenByDescending(p => p.SalesCount);
        }
        else
        {
            ordered = query.OrderByDescending(p => p.SalesCount)
                           .ThenByDescending(p => p.RatingAverage);
        }

        var items = await ordered
            .ThenBy(p => p.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedList<Product>(items, criteria.Page, criteria.PageSize, total);
    }

    public async Task<IReadOnlyList<Product>> GetPopularAsync(
        Guid? categoryId, int take, CancellationToken cancellationToken = default)
    {
        var query = Available().AsNoTracking();
        if (categoryId is { } id) query = query.Where(p => p.CategoryId == id);

        return await query
            .OrderByDescending(p => p.SalesCount)
            .ThenByDescending(p => p.RatingAverage)
            .ThenBy(p => p.Id)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    private static string EscapeLike(string s) =>
        s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
