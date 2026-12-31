using Application.DTOs.Responses;
using Application.Mappers;
using Domain.Abstractions;
using MediatR;
using SharedKernel.Responses;

namespace Application.Categories.Queries;

public record GetCategoryByIdQuery(Guid Id) : IRequest<ItemResponse<CategoryResponse>>;

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, ItemResponse<CategoryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCategoryByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ItemResponse<CategoryResponse>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Id, cancellationToken);
        return category is null
            ? ItemResponse<CategoryResponse>.Failure("Category not found")
            : ItemResponse<CategoryResponse>.Success(CatalogMapper.ToResponse(category));
    }
}
