namespace Subcatalog.Application.Products;

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    ProductCursor? NextCursor = null);
