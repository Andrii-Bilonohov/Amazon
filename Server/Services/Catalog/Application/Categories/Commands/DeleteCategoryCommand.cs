using Domain.Abstractions;
using MediatR;
using SharedKernel.Responses;

namespace Application.Categories.Commands;

public record DeleteCategoryCommand(Guid Id) : IRequest<InfoResponse>;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, InfoResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<InfoResponse> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Id, cancellationToken);
        if (category is null) return InfoResponse.Failure("Category not found");

        if (await _unitOfWork.Categories.HasProductsAsync(request.Id, cancellationToken))
            return InfoResponse.Failure("Category contains products");

        category.MarkDeleted(); // м'яке видалення
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.CommitAsync(cancellationToken);

        return InfoResponse.Success($"Category with id {category.Id} successfully deleted");
    }
}
