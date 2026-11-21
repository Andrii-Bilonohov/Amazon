using Microsoft.EntityFrameworkCore;
using Subcatalog.Application.Common.Interfaces;
using Subcatalog.Application.Products;
using Subcatalog.Application.Subcategories;
using Subcatalog.Domain.Entities;
using Subcatalog.Infrastructure.Persistence;

namespace Subcatalog.Infrastructure.Repositories;

public sealed class CatalogReadRepository(SubcatalogDbContext db) : ICatalogReadRepository
{
    public async Task<IReadOnlyList<SubcategoryDto>> GetSubcategoriesByCategoryIdAsync(
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        var subcategories = await db.Subcategories
            .AsNoTracking()
            .Include(s => s.Attributes)
            .Where(s => s.CategoryId == categoryId && s.IsActive)
            .OrderBy(s => s.SortOrder)
            .ThenBy(s => s.Name)
            .ToListAsync(cancellationToken);

        return subcategories.Select(ToDto).ToList();
    }

    public async Task<SubcategoryDto?> GetSubcategoryByIdAsync(
        Guid subcategoryId,
        CancellationToken cancellationToken)
    {
        var subcategory = await db.Subcategories
            .AsNoTracking()
            .Include(s => s.Attributes)
            .FirstOrDefaultAsync(s => s.Id == subcategoryId && s.IsActive, cancellationToken);

        return subcategory is null ? null : ToDto(subcategory);
    }

    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(
        ProductSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        return await BuildQuery(criteria)
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .Select(p => new ProductDto(p.Id, p.Name, p.Price))
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountProductsAsync(
        ProductSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        return BuildQuery(criteria).CountAsync(cancellationToken);
    }

    private IQueryable<SubcategoryProduct> BuildQuery(ProductSearchCriteria criteria)
    {
        var query = db.Products
            .AsNoTracking()
            .Where(p => p.SubcategoryId == criteria.SubcategoryId);

        if (criteria.Search is not null)
        {
            var pattern = $"%{EscapeLike(criteria.Search)}%";
            query = query.Where(p => EF.Functions.ILike(p.Name, pattern));
        }

        if (criteria.MinPrice is { } minPrice)
            query = query.Where(p => p.Price >= minPrice);

        if (criteria.MaxPrice is { } maxPrice)
            query = query.Where(p => p.Price <= maxPrice);

        // Між ключами — AND, між значеннями одного ключа — OR (без урахування регістру).
        foreach (var (key, values) in criteria.Filters)
        {
            var attributeKey = key;
            var lowered = values.Select(v => v.ToLowerInvariant()).ToArray();

            query = query.Where(p => p.Values.Any(
                v => v.AttributeKey == attributeKey && lowered.Contains(v.Value.ToLower())));
        }

        return query;
    }

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    private static SubcategoryDto ToDto(Subcategory subcategory) =>
        new(
            subcategory.Id,
            subcategory.CategoryId,
            subcategory.Name,
            subcategory.Slug,
            subcategory.SortOrder,
            subcategory.Attributes
                .OrderBy(a => a.Name)
                .Select(a => new SpecificationAttributeDto(
                    a.Id,
                    a.Key,
                    a.Name,
                    a.Type.ToString(),
                    a.Options,
                    a.IsFilterable))
                .ToList());
}