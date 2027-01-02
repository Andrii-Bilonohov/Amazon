using Cart.Application.Abstractions;
using Cart.Application.DTOs;
using Cart.Domain.Abstractions;
using Cart.Domain.Exceptions;
using SharedKernel.Responses;

namespace Cart.Application.Commands;

public sealed record AddCartItemCommand(Guid UserId, Guid ProductId, int Quantity);

public sealed class AddCartItemHandler(
    IUnitOfWork unitOfWork, IProductProjectionRepository products, CartCommandExecutor executor)
{
    public Task<ItemResponse<CartDto>> HandleAsync(AddCartItemCommand command, CancellationToken ct = default) =>
        executor.ExecuteAsync(async () =>
        {
            var product = await products.GetByIdAsync(command.ProductId, ct)
                          ?? throw new CartDomainException("Product not found.");
            var existing = await unitOfWork.Carts.GetByUserIdAsync(command.UserId, ct);
            var cart = existing ?? Domain.Entities.Cart.Create(command.UserId);

            cart.AddItem(product, command.Quantity);

            if (existing is null) unitOfWork.Carts.Add(cart);
            else unitOfWork.Carts.Update(cart);
            await unitOfWork.CommitAsync(ct);

            return await CartViewBuilder.BuildAsync(command.UserId, cart, products, ct);
        });
}
