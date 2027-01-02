using Application.DTOs.Responses;
using Application.Mappers;
using Domain.Abstractions;
using FluentValidation;
using MediatR;

namespace Application.Products.Queries;

/// <summary>
/// Загальний пошук каталогу: текст + головна категорія. Пошук за параметрами підкатегорії — у сервісі SubCatalog.
/// GET /api/products?q=навушники&amp;categoryId=..&amp;page=1&amp;pageSize=20
/// </summary>
public record SearchProductsQuery : IRequest<PagedResponse<ProductListItemResponse>>
{
    public string? Q { get; init; }
    public Guid? CategoryId { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public class SearchProductsQueryValidator : AbstractValidator<SearchProductsQuery>
{
    public SearchProductsQueryValidator()
    {
        RuleFor(x => x.Q).MaximumLength(200);
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public class SearchProductsQueryHandler : IRequestHandler<SearchProductsQuery, PagedResponse<ProductListItemResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchProductsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<PagedResponse<ProductListItemResponse>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
    {
        var terms = (request.Q ?? "")
            .Split([' ', '\t', ',', ';', '.', '-', '/'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(t => t.ToLowerInvariant())
            .Distinct()
            .Take(8)
            .ToList();

        var page = await _unitOfWork.Products.SearchAvailableAsync(
            new ProductSearchCriteria(terms, request.CategoryId, request.Page, request.PageSize), cancellationToken);

        return PagedResponse<ProductListItemResponse>.Success(
            page.Items.Select(CatalogMapper.ToListItem).ToList(), page.Page, page.PageSize, page.TotalCount);
    }
}
