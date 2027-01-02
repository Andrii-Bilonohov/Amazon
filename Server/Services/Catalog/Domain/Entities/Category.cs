using SharedKernel.Domain;

namespace Domain.Entities;

/// <summary>Головний розділ каталогу (показується в Header). Підкатегорії належать сервісу SubCatalog.</summary>
public class Category : AggregateRoot
{
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public string? ImageUrl { get; private set; }

    private Category() { }

    public static Category Create(string name, string slug, int sortOrder, string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Category name required.");
        if (string.IsNullOrWhiteSpace(slug)) throw new ArgumentException("Category slug required.");

        return new Category
        {
            Name = name.Trim(),
            Slug = slug,
            SortOrder = sortOrder,
            ImageUrl = imageUrl
        };
    }

    public void Update(string name, int sortOrder, string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Category name required.");

        Name = name.Trim();
        SortOrder = sortOrder;
        ImageUrl = imageUrl;
        Touch();
    }

    public void MarkDeleted() => Delete();
}
