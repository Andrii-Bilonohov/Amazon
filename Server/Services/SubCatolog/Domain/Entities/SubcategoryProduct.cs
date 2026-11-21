using Subcatalog.Domain.Exceptions;

namespace Subcatalog.Domain.Entities;

/// <summary>
/// Товар у підкатегорії: локальна копія потрібних полів (назва, ціна) + значення характеристик для фільтрів.
/// Сам товар живе в іншому сервісі; тут Id збігається з Id товару там (оновлюється подіями, напр. через RabbitMQ).
/// </summary>
public class SubcategoryProduct
{
    private readonly List<ProductAttributeValue> _values = new();

    private SubcategoryProduct() { }                           // для EF Core

    /// <summary>Id товару в сервісі, якому він належить.</summary>
    public Guid Id { get; private set; }
    public Guid SubcategoryId { get; private set; }
    public string Name { get; private set; } = null!;
    public decimal Price { get; private set; }
    public IReadOnlyCollection<ProductAttributeValue> Values => _values.AsReadOnly();

    public static SubcategoryProduct Create(Guid productId, Guid subcategoryId, string name, decimal price)
    {
        if (productId == Guid.Empty)
            throw new DomainException("ProductId cannot be empty.");
        if (subcategoryId == Guid.Empty)
            throw new DomainException("SubcategoryId cannot be empty.");

        return new SubcategoryProduct
        {
            Id = productId,
            SubcategoryId = subcategoryId,
            Name = NormalizeName(name),
            Price = ValidatePrice(price)
        };
    }

    public void Update(string name, decimal price)
    {
        Name = NormalizeName(name);
        Price = ValidatePrice(price);
    }

    /// <summary>Переносить товар в іншу підкатегорію; старі значення характеристик втрачають сенс і видаляються.</summary>
    public void MoveTo(Guid subcategoryId)
    {
        if (subcategoryId == Guid.Empty)
            throw new DomainException("SubcategoryId cannot be empty.");

        if (subcategoryId == SubcategoryId)
            return;

        SubcategoryId = subcategoryId;
        _values.Clear();
    }

    public void SetValue(SpecificationAttribute attribute, string value)
    {
        ArgumentNullException.ThrowIfNull(attribute);

        if (attribute.SubcategoryId != SubcategoryId)
            throw new DomainException($"Attribute '{attribute.Key}' does not belong to the product's subcategory.");

        var normalized = attribute.NormalizeValue(value);
        var existing = _values.FirstOrDefault(v => v.AttributeId == attribute.Id);

        if (existing is null)
            _values.Add(new ProductAttributeValue(Id, attribute.Id, attribute.Key, normalized));
        else
            existing.ChangeValue(normalized);
    }

    public void ClearValue(string key)
    {
        var normalizedKey = SpecificationAttribute.NormalizeKey(key);
        _values.RemoveAll(v => v.AttributeKey == normalizedKey);
    }

    private static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name cannot be empty.");

        return name.Trim();
    }

    private static decimal ValidatePrice(decimal price)
    {
        if (price < 0)
            throw new DomainException("Price cannot be negative.");

        return price;
    }
}
