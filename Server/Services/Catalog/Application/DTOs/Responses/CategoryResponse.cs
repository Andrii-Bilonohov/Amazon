namespace Application.DTOs.Responses;

public record CategoryResponse
(
    Guid Id,
    string Name,
    string Slug,
    int SortOrder,
    string? ImageUrl
);
