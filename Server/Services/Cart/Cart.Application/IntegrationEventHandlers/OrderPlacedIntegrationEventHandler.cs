using Cart.Domain.Abstractions;
using EventBus.CartEvents;

namespace Cart.Application.IntegrationEventHandlers;

public sealed class OrderPlacedIntegrationEventHandler(IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(CartOrderPlacedIntegration message, CancellationToken ct = default)
    {
        // порожній Guid означає, що контракт Order змінився: повідомлення має піти в error-чергу
        if (message.CustomerId == Guid.Empty)
            throw new InvalidOperationException("OrderPlaced event has no CustomerId.");

        var cart = await unitOfWork.Carts.GetByUserIdAsync(message.CustomerId, ct);
        if (cart is null) return;

        cart.Clear();
        unitOfWork.Carts.Remove(cart);
        await unitOfWork.CommitAsync(ct);
    }
}
