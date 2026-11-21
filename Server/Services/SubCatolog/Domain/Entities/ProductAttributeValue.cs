namespace Subcatalog.Domain.Entities;

/// <summary>
/// Значення характеристики для конкретного товару (Бренд = "Samsung").
/// Створюється тільки через <see cref="SubcategoryProduct.SetValue"/>.
/// </summary>
public class ProductAttributeValue
{
    private ProductAttributeValue() { }                        // для EF Core

    internal ProductAttributeValue(Guid productId, Guid attributeId, string attributeKey, string value)
    {
        ProductId = productId;
        AttributeId = attributeId;
        AttributeKey = attributeKey;
        Value = value;
    }

    public Guid ProductId { get; private set; }
    public Guid AttributeId { get; private set; }
    /// <summary>Копія ключа характеристики, щоб фільтрувати без join (brand, diagonal...).</summary>
    public string AttributeKey { get; private set; } = null!;
    public string Value { get; private set; } = null!;

    internal void ChangeValue(string value) => Value = value;
}
