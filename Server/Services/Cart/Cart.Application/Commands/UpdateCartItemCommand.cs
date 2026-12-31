using Cart.Application.Abstractions;
using Cart.Application.DTOs;
using Cart.Domain.Abstractions;
using Cart.Domain.Exceptions;
using SharedKernel.Responses;

namespace Cart.Application.Commands;

public sealed record UpdateCartItemCommand(Guid UserId, Guid ProductId, int Quantity);

public sealed class UpdateCartItemHandler(
    IUnitOfWork unitOfWork, IProductProjectionRepository products, CartCommandExecutor executor)
{
    public Task<ItemResponse<CartDto>> HandleAsync(UpdateCartItemCommand command, CancellationToken ct = default) =>
        executor.ExecuteAsync(async () =>
        {
            var cart = await unitOfWork.Carts.GetByUserIdAsync(command.UserId, ct)
                       ?? throw new CartDomainException("Cart is empty.");
            var product = await products.GetByIdAsync(command.ProductId, ct)
                          ?? throw new CartDomainException("Product not found.");

            cart.UpdateItem(product, command.Quantity);
            unitOfWork.Carts.Update(cart);
            await unitOfWork.CommitAsync(ct);

            return await CartViewBuilder.BuildAsync(command.UserId, cart, products, ct);
        });
}
