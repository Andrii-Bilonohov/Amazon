namespace Subcatalog.Application.Products;

/// <summary>
/// Уже перевірені й нормалізовані умови пошуку, які Application передає в репозиторій.
/// Ключі Filters — у нижньому регістрі, значення Select — у канонічному написанні, числа — в єдиному форматі.
/// </summary>
public sealed record ProductSearchCriteria(
    Guid SubcategoryId,
    string? Search,
    decimal? MinPrice,
    decimal? MaxPrice,
    IReadOnlyDictionary<string, string[]> Filters,
    int Page,
    int PageSize,
    string? AfterName = null,
    Guid? AfterId = null);
