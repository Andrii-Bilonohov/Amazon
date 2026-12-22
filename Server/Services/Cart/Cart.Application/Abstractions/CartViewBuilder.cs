using Cart.Application.DTOs;
using Cart.Domain.Abstractions;

namespace Cart.Application.Abstractions;

internal static class CartViewBuilder
{
    /// Показує актуальні дані Catalog; PreviousPrice заповнюється, якщо ціна змінилася.
    public static async Task<CartDto> BuildAsync(
        Guid userId, Domain.Entities.Cart? cart, IProductProjectionRepository products, CancellationToken ct)
    {
        if (cart is null) return new CartDto(userId, [], 0);

        var live = await products.GetByIdsAsync(cart.Items.Select(i => i.ProductId), ct);
        var items = cart.Items.Select(i =>
        {
            var p = live.GetValueOrDefault(i.ProductId);
            if (p is null || p.IsDeleted)
                return new CartItemDto(i.ProductId, i.ProductName, i.UnitPrice, i.Currency,
                    i.Quantity, i.PictureUrl, false, null);

            return new CartItemDto(i.ProductId, p.Name, p.Price, p.Currency, i.Quantity, p.PictureUrl,
                p.IsAvailable && i.Quantity <= p.Stock, p.Price != i.UnitPrice ? i.UnitPrice : null);
        }).ToList();

        return new CartDto(userId, items, items.Where(i => i.IsAvailable).Sum(i => i.UnitPrice * i.Quantity));
    }
}
