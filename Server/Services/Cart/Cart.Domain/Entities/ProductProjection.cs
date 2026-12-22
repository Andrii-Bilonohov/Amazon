namespace Cart.Domain.Entities;

/// Локальна копія товару з Catalog (read model).
public sealed record ProductProjection(
    Guid ProductId, string Name, decimal Price, string Currency, int Stock,
    string? PictureUrl, bool IsActive, bool IsDeleted, DateTime UpdatedAtUtc)
{
    public bool IsAvailable => IsActive && !IsDeleted && Stock > 0;
}
