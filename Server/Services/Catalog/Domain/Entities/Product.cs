using Domain.Events;
using SharedKernel.Domain;

namespace Domain.Entities;

public class Product : AggregateRoot
{
    public const int MaxImages = 10;

    private readonly List<string> _imageUrls = [];

    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? Description { get; private set; }
    public string? Keywords { get; private set; }
    public decimal Price { get; private set; }
    public string Currency { get; private set; } = "UAH";
    public int Stock { get; private set; }
    public bool IsActive { get; private set; }

    public Guid CategoryId { get; private set; }
    /// <summary>Id підкатегорії із сервісу SubCatalog. Зв'язок між сервісами логічний (без FK).</summary>
    public Guid? SubcategoryId { get; private set; }

    public double RatingAverage { get; private set; }
    public int RatingCount { get; private set; }
    /// <summary>Кількість проданих одиниць; зростає при OrderPlacedIntegration. Основа «популярних».</summary>
    public int SalesCount { get; private set; }

    public IReadOnlyList<string> ImageUrls => _imageUrls;

    /// <summary>Те, що бачить покупець: активний, не видалений, є на складі.</summary>
    public bool IsAvailable => IsActive && !IsDeleted && Stock > 0;

    private Product() { }

    public static Product Create(
        string name, string slugBase, string? description, string? keywords, decimal price, string currency,
        int stock, Guid categoryId, Guid? subcategoryId, IEnumerable<string>? imageUrls, bool isActive)
    {
        var product = new Product();
        product.Slug = $"{slugBase}-{product.Id.ToString("N")[..8]}";
        product.Apply(name, description, keywords, price, currency, stock, categoryId, subcategoryId, imageUrls, isActive);

        product.Raise(new ProductCreated(product));
        return product;
    }

    public void Update(
        string name, string? description, string? keywords, decimal price, string currency,
        int stock, Guid categoryId, Guid? subcategoryId, IEnumerable<string>? imageUrls, bool isActive)
    {
        Apply(name, description, keywords, price, currency, stock, categoryId, subcategoryId, imageUrls, isActive);
        MarkUpdated();
    }

    public void SetStock(int stock)
    {
        if (stock < 0) throw new ArgumentException("Stock cannot be negative.");

        Stock = stock;
        Touch();
        MarkUpdated();
    }

    /// <summary>Піднімає ProductUpdated (не дублює, якщо в цій транзакції вже є подія щодо товару).</summary>
    public void MarkUpdated()
    {
        if (DomainEvents.Any(e => e is ProductCreated or ProductUpdated or ProductDeleted)) return;
        Raise(new ProductUpdated(this));
    }

    /// <summary>М'яке видалення.</summary>
    public void MarkDeleted()
    {
        if (IsDeleted) return;

        Delete();
        IsActive = false;
        Raise(new ProductDeleted(Id));
    }

    private void Apply(
        string name, string? description, string? keywords, decimal price, string currency,
        int stock, Guid categoryId, Guid? subcategoryId, IEnumerable<string>? imageUrls, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Product name required.");
        if (price <= 0) throw new ArgumentException("Price must be greater than zero.");
        if (stock < 0) throw new ArgumentException("Stock cannot be negative.");
        if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length != 3) throw new ArgumentException("Currency must be a 3-letter code.");

        var images = imageUrls?.Where(u => !string.IsNullOrWhiteSpace(u)).Select(u => u.Trim()).ToList() ?? [];
        if (images.Count > MaxImages) throw new ArgumentException($"A product can have at most {MaxImages} images.");

        Name = name.Trim();
        Description = description?.Trim();
        Keywords = keywords?.Trim();
        Price = price;
        Currency = currency.Trim().ToUpperInvariant();
        Stock = stock;
        CategoryId = categoryId;
        SubcategoryId = subcategoryId;
        IsActive = isActive;
        _imageUrls.Clear();
        _imageUrls.AddRange(images);
        Touch();
    }
}
