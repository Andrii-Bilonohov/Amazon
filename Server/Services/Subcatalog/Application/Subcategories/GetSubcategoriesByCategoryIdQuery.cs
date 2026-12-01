using MediatR;

namespace Subcatalog.Application.Subcategories;

public sealed record GetSubcategoriesByCategoryIdQuery(Guid CategoryId)
    : IRequest<IReadOnlyList<SubcategoryDto>>;
