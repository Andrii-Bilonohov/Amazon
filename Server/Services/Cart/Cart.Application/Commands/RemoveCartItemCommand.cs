using Cart.Application.Abstractions;
using Cart.Application.DTOs;
using Cart.Domain.Abstractions;
using SharedKernel.Responses;

namespace Cart.Application.Commands;

public sealed record RemoveCartItemCommand(Guid UserId, Guid ProductId);

public sealed class RemoveCartItemHandler(
    IUnitOfWork unitOfWork, IProductProjectionRepository products, CartCommandExecutor executor)
{
    public Task<ItemResponse<CartDto>> HandleAsync(RemoveCartItemCommand command, CancellationToken ct = default) =>
        executor.ExecuteAsync(async () =>
        {
            var cart = await unitOfWork.Carts.GetByUserIdAsync(command.UserId, ct);
            if (cart is not null && cart.RemoveItem(command.ProductId))
            {
                if (cart.Items.Count == 0) unitOfWork.Carts.Remove(cart);
                else unitOfWork.Carts.Update(cart);
                await unitOfWork.CommitAsync(ct);
            }

            return await CartViewBuilder.BuildAsync(command.UserId, cart, products, ct);
        });
}
