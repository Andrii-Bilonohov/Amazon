using Domain.Abstractions;
using MediatR;
using SharedKernel.Responses;

namespace Application.Products.Commands;

public record DeleteProductCommand(Guid Id) : IRequest<InfoResponse>;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, InfoResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<InfoResponse> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken);
        if (product is null) return InfoResponse.Failure("Product not found");

        product.MarkDeleted(); // м'яке видалення
        _unitOfWork.Products.Update(product);
        await _unitOfWork.CommitAsync(cancellationToken); // ProductDeletedIntegration

        return InfoResponse.Success($"Product with id {product.Id} successfully deleted");
    }
}
