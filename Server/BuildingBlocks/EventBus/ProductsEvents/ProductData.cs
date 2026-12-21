namespace EventBus.ProductsEvents;

/// <summary>Повний знімок товару: споживачеві (SubCatalog тощо) не потрібно робити зворотний запит у Catalog.</summary>
public record ProductData
(
    Guid ProductId,
    string Name,
    string Slug,
    string? Description,
    string? Keywords,
    decimal Price,
    string Currency,
    int Stock,
    bool IsActive,
    Guid CategoryId,
    Guid? SubcategoryId,
    IReadOnlyList<string> ImageUrls
);
