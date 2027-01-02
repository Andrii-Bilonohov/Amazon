using Application.DTOs.Responses;
using Application.Mappers;
using Domain.Abstractions;
using MediatR;
using SharedKernel.Requests;
using SharedKernel.Responses;

namespace Application.Categories.Queries;

/// <summary>
/// Головні розділи каталогу для Header. За замовчуванням лише ті, де є доступні товари.
/// IncludeEmpty = true — для адмінки.
/// </summary>
public record GetCategoriesQuery(bool IncludeEmpty = false) : IRequest<ListResponse<CategoryResponse>>;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, ListResponse<CategoryResponse>>
{
    private const int MaxCategories = 500;
    private readonly IUnitOfWork _unitOfWork;

    public GetCategoriesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ListResponse<CategoryResponse>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        // головних розділів небагато — віддаємо всі одним запитом
        var page = new Request(Limit: MaxCategories, Offset: 0);

        var categories = request.IncludeEmpty
            ? await _unitOfWork.Categories.GetAllAsync(page, cancellationToken)
            : await _unitOfWork.Categories.GetWithAvailableProductsAsync(page, cancellationToken);

        var data = categories
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Select(CatalogMapper.ToResponse)
            .ToList();

        return ListResponse<CategoryResponse>.Success(data);
    }
}
