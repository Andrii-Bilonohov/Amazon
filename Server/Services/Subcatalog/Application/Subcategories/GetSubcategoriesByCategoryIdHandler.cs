using MediatR;
using Subcatalog.Application.Common.Interfaces;

namespace Subcatalog.Application.Subcategories;

public sealed class GetSubcategoriesByCategoryIdHandler(
    ICatalogReadRepository repository)
    : IRequestHandler<GetSubcategoriesByCategoryIdQuery,
        IReadOnlyList<SubcategoryDto>>
{
    public Task<IReadOnlyList<SubcategoryDto>> Handle(
        GetSubcategoriesByCategoryIdQuery request,
        CancellationToken cancellationToken)
    {
        return repository.GetSubcategoriesByCategoryIdAsync(
            request.CategoryId,
            cancellationToken);
    }
}
