using System.Text.Json.Serialization;
using Application.DTOs.Responses;
using Application.Mappers;
using Domain.Abstractions;
using MediatR;
using FluentValidation;
using SharedKernel.Responses;

namespace Application.Products.Commands;

public record UpdateProductCommand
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
) : IRequest<ItemResponse<ProductResponse>>, IProductFields
{
    /// <summary>Береться з маршруту, а не з тіла запиту.</summary>
    [JsonIgnore] public Guid Id { get; init; }
}

public class UpdateProductCommandValidator : ProductFieldsValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator() => RuleFor(x => x.Id).NotEmpty();
}

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ItemResponse<ProductResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ItemResponse<ProductResponse>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken);
        if (product is null) return ItemResponse<ProductResponse>.Failure("Product not found");

        if (!await _unitOfWork.Categories.ExistsAsync(request.CategoryId, cancellationToken))
            return ItemResponse<ProductResponse>.Failure("Category not found");

        product.Update(request.Name, request.Description, request.Keywords, request.Price, request.Currency,
            request.Stock, request.CategoryId, request.SubcategoryId, request.ImageUrls, request.IsActive);

        _unitOfWork.Products.Update(product);
        await _unitOfWork.CommitAsync(cancellationToken); // ProductUpdatedIntegration

        return ItemResponse<ProductResponse>.Success(CatalogMapper.ToResponse(product));
    }
}
