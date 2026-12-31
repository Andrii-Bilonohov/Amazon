using Cart.Domain.Events;
using Cart.Domain.Exceptions;
using SharedKernel.Domain;

namespace Cart.Domain.Entities;

/// Ключ кошика - UserId (BaseEntity.Id).
public sealed class Cart : AggregateRoot
{
    private readonly List<CartItem> _items = [];

    public Guid UserId => Id;
    public IReadOnlyList<CartItem> Items => _items;

    private Cart() { }

    public static Cart Create(Guid userId) => Restore(userId, []);

    public static Cart Restore(Guid userId, IEnumerable<CartItem> items)
    {
        if (userId == Guid.Empty) throw new CartDomainException("UserId is required.");
        var cart = new Cart { Id = userId };
        cart._items.AddRange(items);
        return cart;
    }

    public void AddItem(ProductProjection product, int quantity)
    {
        if (quantity <= 0) throw new CartDomainException("Quantity must be greater than zero.");

        var item = _items.FirstOrDefault(i => i.ProductId == product.ProductId);
        var total = (long)quantity + (item?.Quantity ?? 0);
        EnsureCanHold(product, total);

        if (item is null)
        {
            if (_items.Any(i => i.Currency != product.Currency))
                throw new CartDomainException("Cannot mix currencies in one cart.");

            _items.Add(new CartItem(product.ProductId, product.Name, product.Price,
                product.Currency, quantity, product.PictureUrl));
            Raise(new CartItemAdded(UserId, product.ProductId, quantity));
        }
        else
        {
            item.Set(product, (int)total);
            Raise(new CartItemUpdated(UserId, product.ProductId, item.Quantity));
        }

        Touch();
    }

    public void UpdateItem(ProductProjection product, int quantity)
    {
        var item = _items.FirstOrDefault(i => i.ProductId == product.ProductId)
                   ?? throw new CartDomainException("Product is not in the cart.");
        if (quantity <= 0) throw new CartDomainException("Quantity must be greater than zero.");
        EnsureCanHold(product, quantity);

        item.Set(product, quantity);
        Touch();
        Raise(new CartItemUpdated(UserId, product.ProductId, quantity));
    }

    public bool RemoveItem(Guid productId)
    {
        if (_items.RemoveAll(i => i.ProductId == productId) == 0) return false;

        Touch();
        Raise(new CartItemRemoved(UserId, productId));
        return true;
    }

    public void Clear()
    {
        _items.Clear();
        Touch();
        Raise(new CartCleared(UserId));
    }

    private static void EnsureCanHold(ProductProjection product, long quantity)
    {
        if (!product.IsAvailable) throw new CartDomainException("Product is unavailable.");
        if (quantity > product.Stock) throw new CartDomainException($"Only {product.Stock} left in stock.");
    }
}
