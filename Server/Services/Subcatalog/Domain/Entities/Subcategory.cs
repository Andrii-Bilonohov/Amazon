using Subcatalog.Domain.Enums;
using Subcatalog.Domain.Exceptions;

namespace Subcatalog.Domain.Entities;

public class Subcategory
{
    private readonly List<SpecificationAttribute> _attributes = new();

    private Subcategory() { }              // для EF Core

    public Guid Id { get; private set; }
    /// <summary>Id категорії в сервісі Catalog (зв'язок тільки за значенням, без foreign key між БД).</summary>
    public Guid CategoryId { get; private set; }
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public IReadOnlyCollection<SpecificationAttribute> Attributes => _attributes.AsReadOnly();

    public static Subcategory Create(Guid categoryId, string name, string slug, int sortOrder)
    {
        if (categoryId == Guid.Empty)
            throw new DomainException("CategoryId cannot be empty.");

        return new Subcategory
        {
            Id = Guid.NewGuid(),
            CategoryId = categoryId,
            Name = NormalizeName(name),
            Slug = NormalizeSlug(slug),
            SortOrder = sortOrder
        };
    }

    public void Rename(string name, string slug)
    {
        Name = NormalizeName(name);
        Slug = NormalizeSlug(slug);
    }

    public void MoveToCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new DomainException("CategoryId cannot be empty.");

        CategoryId = categoryId;
    }

    public void ChangeSortOrder(int sortOrder) => SortOrder = sortOrder;

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;

    public SpecificationAttribute? FindAttribute(string key)
    {
        var normalizedKey = SpecificationAttribute.NormalizeKey(key);
        return _attributes.FirstOrDefault(a => a.Key == normalizedKey);
    }

    public SpecificationAttribute AddAttribute(
        string key,
        string name,
        AttributeType type,
        IEnumerable<string>? options,
        bool isFilterable)
    {
        var normalizedKey = SpecificationAttribute.NormalizeKey(key);

        if (_attributes.Any(a => a.Key == normalizedKey))
            throw new DomainException($"Attribute with key '{normalizedKey}' already exists.");

        var attribute = new SpecificationAttribute(Id, normalizedKey, name, type, options, isFilterable);
        _attributes.Add(attribute);
        return attribute;
    }

    public void RemoveAttribute(string key)
    {
        var normalizedKey = SpecificationAttribute.NormalizeKey(key);
        var attribute = _attributes.FirstOrDefault(a => a.Key == normalizedKey);

        if (attribute is null)
            throw new DomainException($"Attribute with key '{normalizedKey}' does not exist.");

        _attributes.Remove(attribute);
    }

    private static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name cannot be empty.");

        return name.Trim();
    }

    private static string NormalizeSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            throw new DomainException("Slug cannot be empty.");

        var normalized = slug.Trim().ToLowerInvariant();

        if (!normalized.All(c => char.IsLetterOrDigit(c) || c == '-'))
            throw new DomainException("Slug may contain only letters, digits and '-'.");

        return normalized;
    }
}
