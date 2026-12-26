using System.Linq.Expressions;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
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
        var query = BuildQuery(criteria);

        var usesKeysetPagination = criteria.AfterName is { } afterName && criteria.AfterId is { } afterId;
        if (usesKeysetPagination)
        {
            query = query.Where(p => string.Compare(p.Name, criteria.AfterName!) > 0
                || (p.Name == criteria.AfterName && p.Id.CompareTo(criteria.AfterId!.Value) > 0));
        }

        IQueryable<SubcategoryProduct> orderedQuery = query.OrderBy(p => p.Name).ThenBy(p => p.Id);
        if (!usesKeysetPagination)
            orderedQuery = orderedQuery.Skip((criteria.Page - 1) * criteria.PageSize);

        return await orderedQuery
            .Take(criteria.PageSize + 1)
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

        // JSONB containment використовує GIN-індекс; між ключами — AND, між значеннями — OR.
        foreach (var (key, values) in criteria.Filters)
            query = ApplyAttributeFilter(query, key, values);

        return query;
    }

    private static IQueryable<SubcategoryProduct> ApplyAttributeFilter(
        IQueryable<SubcategoryProduct> query,
        string key,
        IReadOnlyCollection<string> values)
    {
        var parameter = Expression.Parameter(typeof(SubcategoryProduct), "product");
        var attributes = Expression.Call(
            typeof(EF),
            nameof(EF.Property),
            new[] { typeof(Dictionary<string, string>) },
            parameter,
            Expression.Constant("_values"));
        var functions = Expression.Property(null, typeof(EF), nameof(EF.Functions));
        var jsonContains = typeof(NpgsqlJsonDbFunctionsExtensions)
            .GetMethods()
            .Single(method => method.Name == nameof(NpgsqlJsonDbFunctionsExtensions.JsonContains)
                && method.GetParameters().Length == 3);

        Expression? matches = null;
        foreach (var value in values)
        {
            var json = JsonSerializer.Serialize(new Dictionary<string, string>
            {
                [key] = value.ToLowerInvariant()
            });
            var contains = Expression.Call(
                jsonContains,
                functions,
                Expression.Convert(attributes, typeof(object)),
                Expression.Constant(json, typeof(object)));

            matches = matches is null ? contains : Expression.OrElse(matches, contains);
        }

        return matches is null
            ? query
            : query.Where(Expression.Lambda<Func<SubcategoryProduct, bool>>(matches, parameter));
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