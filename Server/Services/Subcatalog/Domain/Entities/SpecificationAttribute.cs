using System.Globalization;
using Subcatalog.Domain.Enums;
using Subcatalog.Domain.Exceptions;

namespace Subcatalog.Domain.Entities;

/// <summary>
/// Динамічна характеристика підкатегорії (бренд, діагональ, колір...), яка може бути фільтром.
/// Створюється тільки через <see cref="Subcategory.AddAttribute"/>.
/// </summary>
public class SpecificationAttribute
{
    private List<string> _options = new();

    private SpecificationAttribute() { }                       // для EF Core

    public Guid Id { get; private set; }
    public Guid SubcategoryId { get; private set; }
    public string Key { get; private set; } = null!;           // "brand", "diagonal" (нижній регістр)
    public string Name { get; private set; } = null!;          // "Бренд", "Діагональ"
    public AttributeType Type { get; private set; }
    public IReadOnlyList<string> Options => _options.AsReadOnly();   // для Select
    public bool IsFilterable { get; private set; } = true;

    internal SpecificationAttribute(
        Guid subcategoryId,
        string key,
        string name,
        AttributeType type,
        IEnumerable<string>? options,
        bool isFilterable)
    {
        if (subcategoryId == Guid.Empty)
            throw new DomainException("SubcategoryId cannot be empty.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name cannot be empty.");

        var cleaned = (options ?? Enumerable.Empty<string>())
            .Where(o => !string.IsNullOrWhiteSpace(o))
            .Select(o => o.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (type == AttributeType.Select && cleaned.Count == 0)
            throw new DomainException("Options cannot be empty for Select type.");

        Id = Guid.NewGuid();
        SubcategoryId = subcategoryId;
        Key = NormalizeKey(key);
        Name = name.Trim();
        Type = type;
        IsFilterable = isFilterable;

        if (type == AttributeType.Select)
            _options.AddRange(cleaned);
    }

    /// <summary>Ключ: літери/цифри/'_'/'-', приводиться до нижнього регістру ("Brand" == "brand").</summary>
    public static string NormalizeKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new DomainException("Key cannot be empty.");

        var normalized = key.Trim().ToLowerInvariant();

        if (!normalized.All(c => char.IsAsciiLetterOrDigit(c) || c == '_' || c == '-'))
            throw new DomainException("Key may contain only latin letters, digits, '_' and '-'.");

        return normalized;
    }

    /// <summary>Єдиний формат запису числа (інваріантна культура, без зайвих нулів): "27.50" -> "27.5".</summary>
    public static bool TryNormalizeNumber(string? value, out string normalized)
    {
        normalized = string.Empty;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (!decimal.TryParse(value.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
            return false;

        normalized = number.ToString("0.####################", CultureInfo.InvariantCulture);
        return true;
    }

    /// <summary>Перевіряє значення згідно з типом характеристики і повертає його в нормалізованому вигляді.</summary>
    public string NormalizeValue(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException($"Value for attribute '{Key}' cannot be empty.");

        var trimmed = value.Trim();

        switch (Type)
        {
            case AttributeType.Number:
                if (!TryNormalizeNumber(trimmed, out var number))
                    throw new DomainException($"Value '{trimmed}' for attribute '{Key}' must be a number.");
                return number;

            case AttributeType.Select:
                var option = _options.FirstOrDefault(o => string.Equals(o, trimmed, StringComparison.OrdinalIgnoreCase));
                return option ?? throw new DomainException($"Value '{trimmed}' is not an option of attribute '{Key}'.");

            default:
                return trimmed;
        }
    }
}
