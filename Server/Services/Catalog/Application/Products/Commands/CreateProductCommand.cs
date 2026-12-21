using Application.Common;
using Application.DTOs.Responses;
using Application.Mappers;
using Domain.Abstractions;
using Domain.Entities;
using MediatR;
using SharedKernel.Responses;

namespace Application.Products.Commands;

public record CreateProductCommand
(
    string Name,
    string? Description,
    string? Keywords,
    decimal Price,
    string Currency,
    int Stock,
    Guid CategoryId,
    Guid? SubcategoryId,
    IReadOnlyList<string>? ImageUrls,
    bool IsActive = true
) : IRequest<ItemResponse<ProductResponse>>, IProductFields;

public class CreateProductCommandValidator : ProductFieldsValidator<CreateProductCommand>;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ItemResponse<ProductResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ItemResponse<ProductResponse>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (!await _unitOfWork.Categories.ExistsAsync(request.CategoryId, cancellationToken))
            return ItemResponse<ProductResponse>.Failure("Category not found");

        var product = Product.Create(
            request.Name, Slugifier.Slugify(request.Name), request.Description, request.Keywords,
            request.Price, request.Currency, request.Stock, request.CategoryId, request.SubcategoryId,
            request.ImageUrls, request.IsActive);

        _unitOfWork.Products.Add(product);
        await _unitOfWork.CommitAsync(cancellationToken); // тут же публікується ProductCreatedIntegration (outbox)

        return ItemResponse<ProductResponse>.Success(CatalogMapper.ToResponse(product));
    }
}
