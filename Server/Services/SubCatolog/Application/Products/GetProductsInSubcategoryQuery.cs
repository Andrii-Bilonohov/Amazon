using MediatR;

namespace Subcatalog.Application.Products;

/// <param name="Filters">Фільтри за характеристиками: ключ атрибута -> дозволені значення (напр. brand -> [Samsung, LG]).</param>
public sealed record GetProductsInSubcategoryQuery(
    Guid SubcategoryId,
    string? Search = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int Page = 1,
    int PageSize = 20,
    IReadOnlyDictionary<string, IReadOnlyList<string>>? Filters = null)
    : IRequest<PagedResult<ProductDto>>;
