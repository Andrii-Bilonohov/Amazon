using System.Text.Json.Serialization;
using Domain.Abstractions;
using FluentValidation;
using MediatR;
using SharedKernel.Responses;

namespace Application.Products.Commands;

public record UpdateProductStockCommand(int Stock) : IRequest<InfoResponse>
{
    /// <summary>Береться з маршруту, а не з тіла запиту.</summary>
    [JsonIgnore] public Guid Id { get; init; }
}

public class UpdateProductStockCommandValidator : AbstractValidator<UpdateProductStockCommand>
{
    public UpdateProductStockCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Stock).InclusiveBetween(0, 1_000_000);
    }
}

public class UpdateProductStockCommandHandler : IRequestHandler<UpdateProductStockCommand, InfoResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductStockCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<InfoResponse> Handle(UpdateProductStockCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken);
        if (product is null) return InfoResponse.Failure("Product not found");

        product.SetStock(request.Stock);
        _unitOfWork.Products.Update(product);
        await _unitOfWork.CommitAsync(cancellationToken); // ProductUpdatedIntegration

        return InfoResponse.Success($"Stock of product {product.Id} set to {product.Stock}");
    }
}
