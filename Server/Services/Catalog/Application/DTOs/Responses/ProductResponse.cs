namespace Application.DTOs.Responses;

public record ProductResponse
(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    decimal Price,
    string Currency,
    int Stock,
    bool InStock,
    bool IsActive,
    Guid CategoryId,
    Guid? SubcategoryId,
    IReadOnlyList<string> ImageUrls,
    double RatingAverage,
    int RatingCount,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
