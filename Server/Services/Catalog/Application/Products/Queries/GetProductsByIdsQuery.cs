using Application.DTOs.Responses;
using Application.Mappers;
using Domain.Abstractions;
using FluentValidation;
using MediatR;
using SharedKernel.Responses;

namespace Application.Products.Queries;

/// <summary>Актуальні ціна/залишок/фото для списку id (для SubCatalog/BFF). Недоступні товари не повертаються.</summary>
public record GetProductsByIdsQuery(IReadOnlyList<Guid> Ids) : IRequest<ListResponse<ProductListItemResponse>>;

public class GetProductsByIdsQueryValidator : AbstractValidator<GetProductsByIdsQuery>
{
    public GetProductsByIdsQueryValidator()
    {
        RuleFor(x => x.Ids).NotEmpty().Must(i => i.Count <= 100).WithMessage("At most 100 ids per request.");
        RuleForEach(x => x.Ids).NotEmpty();
    }
}

public class GetProductsByIdsQueryHandler : IRequestHandler<GetProductsByIdsQuery, ListResponse<ProductListItemResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductsByIdsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ListResponse<ProductListItemResponse>> Handle(GetProductsByIdsQuery request, CancellationToken cancellationToken)
    {
        var ids = request.Ids.Distinct().ToList();
        var found = (await _unitOfWork.Products.GetAvailableByIdsAsync(ids, cancellationToken)).ToDictionary(p => p.Id);

        var data = ids.Where(found.ContainsKey).Select(id => CatalogMapper.ToListItem(found[id])).ToList(); // порядок як у запиті
        return ListResponse<ProductListItemResponse>.Success(data);
    }
}
