using Application.DTOs.Responses;
using Application.Mappers;
using Domain.Abstractions;
using MediatR;
using SharedKernel.Responses;

namespace Application.Products.Queries;

/// <param name="IncludeUnavailable">true лише для адміністратора: дозволяє бачити неактивні та відсутні на складі товари.</param>
public record GetProductByIdQuery(Guid Id, bool IncludeUnavailable = false) : IRequest<ItemResponse<ProductResponse>>;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ItemResponse<ProductResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ItemResponse<ProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken);

        // каталог не показує те, чого немає
        if (product is null || (!product.IsAvailable && !request.IncludeUnavailable))
            return ItemResponse<ProductResponse>.Failure("Product not found");

        return ItemResponse<ProductResponse>.Success(CatalogMapper.ToResponse(product));
    }
}
