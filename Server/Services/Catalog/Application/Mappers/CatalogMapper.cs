using Application.DTOs.Responses;
using Domain.Entities;

namespace Application.Mappers;

public static class CatalogMapper
{
    public static CategoryResponse ToResponse(Category c) =>
        new(c.Id, c.Name, c.Slug, c.SortOrder, c.ImageUrl);

    public static ProductListItemResponse ToListItem(Product p) =>
        new(p.Id, p.Name, p.Slug, p.Price, p.Currency, p.ImageUrls.FirstOrDefault(),
            p.RatingAverage, p.RatingCount, p.Stock > 0, p.CategoryId, p.SubcategoryId);

    public static ProductResponse ToResponse(Product p) =>
        new(p.Id, p.Name, p.Slug, p.Description, p.Price, p.Currency, p.Stock, p.Stock > 0, p.IsActive,
            p.CategoryId, p.SubcategoryId, p.ImageUrls, p.RatingAverage, p.RatingCount, p.CreatedAt, p.UpdatedAt);
}
