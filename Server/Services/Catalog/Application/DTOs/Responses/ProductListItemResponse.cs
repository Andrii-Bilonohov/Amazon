namespace Application.DTOs.Responses;

public record ProductListItemResponse
(
    Guid Id,
    string Name,
    string Slug,
    decimal Price,
    string Currency,
    string? MainImageUrl,
    double RatingAverage,
    int RatingCount,
    bool InStock,
    Guid CategoryId,
    Guid? SubcategoryId
);
