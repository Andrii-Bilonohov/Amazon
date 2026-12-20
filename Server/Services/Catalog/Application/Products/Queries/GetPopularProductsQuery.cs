using Application.DTOs.Responses;
using Application.Mappers;
using Domain.Abstractions;
using FluentValidation;
using MediatR;
using SharedKernel.Responses;

namespace Application.Products.Queries;

/// <summary>Популярні товари для Home: за кількістю продажів, далі за рейтингом.</summary>
public record GetPopularProductsQuery(int Take = 12, Guid? CategoryId = null)
    : IRequest<ListResponse<ProductListItemResponse>>;

public class GetPopularProductsQueryValidator : AbstractValidator<GetPopularProductsQuery>
{
    public GetPopularProductsQueryValidator() => RuleFor(x => x.Take).InclusiveBetween(1, 50);
}

public class GetPopularProductsQueryHandler : IRequestHandler<GetPopularProductsQuery, ListResponse<ProductListItemResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPopularProductsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ListResponse<ProductListItemResponse>> Handle(GetPopularProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _unitOfWork.Products.GetPopularAsync(request.CategoryId, request.Take, cancellationToken);
        return ListResponse<ProductListItemResponse>.Success(products.Select(CatalogMapper.ToListItem).ToList());
    }
}
