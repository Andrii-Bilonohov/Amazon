namespace Cart.Domain.Entities;

public sealed class CartItem
{
    public Guid ProductId { get; }
    public string ProductName { get; private set; }
    public decimal UnitPrice { get; private set; }
    public string Currency { get; private set; }
    public int Quantity { get; private set; }
    public string? PictureUrl { get; private set; }

    public CartItem(Guid productId, string productName, decimal unitPrice, string currency, int quantity, string? pictureUrl)
    {
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Currency = currency;
        Quantity = quantity;
        PictureUrl = pictureUrl;
    }

    internal void Set(ProductProjection product, int quantity)
    {
        ProductName = product.Name;
        UnitPrice = product.Price;
        Currency = product.Currency;
        PictureUrl = product.PictureUrl;
        Quantity = quantity;
    }
}
