namespace Subcatalog.Application.Subcategories;

public sealed record SubcategoryDto(
    Guid Id,
    Guid CategoryId,
    string Name,
    string Slug,
    int SortOrder,
    IReadOnlyList<SpecificationAttributeDto> Attributes);
