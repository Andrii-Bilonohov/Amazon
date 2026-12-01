namespace Subcatalog.Application.Subcategories;

/// <param name="Type">Text, Number або Select (назва значення enum AttributeType).</param>
public sealed record SpecificationAttributeDto(
    Guid Id,
    string Key,
    string Name,
    string Type,
    IReadOnlyList<string> Options,
    bool IsFilterable);
