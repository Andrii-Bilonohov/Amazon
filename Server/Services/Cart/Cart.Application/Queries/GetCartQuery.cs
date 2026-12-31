using Cart.Application.Abstractions;
using Cart.Application.DTOs;
using Cart.Domain.Abstractions;
using SharedKernel.Responses;

namespace Cart.Application.Queries;

public sealed record GetCartQuery(Guid UserId);

public sealed class GetCartHandler(
    IUnitOfWork unitOfWork, IProductProjectionRepository products, CartCommandExecutor executor)
{
    public Task<ItemResponse<CartDto>> HandleAsync(GetCartQuery query, CancellationToken ct = default) =>
        executor.ExecuteAsync(async () => await CartViewBuilder.BuildAsync(
            query.UserId, await unitOfWork.Carts.GetByUserIdAsync(query.UserId, ct), products, ct));
}
