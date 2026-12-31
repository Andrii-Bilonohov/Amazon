using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Subcatalog.Application.Common.Exceptions;
using Subcatalog.Application.Common.Interfaces;
using Subcatalog.Application.Subcategories;
using Subcatalog.Domain.Entities;
using Subcatalog.Domain.Enums;

namespace Subcatalog.Application.Products;

public sealed class GetProductsInSubcategoryHandler
    : IRequestHandler<GetProductsInSubcategoryQuery, PagedResult<ProductDto>>
{
    private readonly ICatalogReadRepository _repository;

    public GetProductsInSubcategoryHandler(ICatalogReadRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<PagedResult<ProductDto>> Handle(
        GetProductsInSubcategoryQuery request,
        CancellationToken cancellationToken)
    {
        // Формат запиту (Page, PageSize, ціни...) уже перевірив ValidationBehavior + валідатор.
        var subcategory = await _repository.GetSubcategoryByIdAsync(request.SubcategoryId, cancellationToken)
            ?? throw new NotFoundException("Subcategory", request.SubcategoryId);

        var filters = ResolveFilters(subcategory, request.Filters);

        var search = string.IsNullOrWhiteSpace(request.Search)
            ? null
            : request.Search.Trim();

        var criteria = new ProductSearchCriteria(
            subcategory.Id,
            search,
            request.MinPrice,
            request.MaxPrice,
            filters,
            request.Page,
            request.PageSize,
            request.AfterName,
            request.AfterId);

        var totalCount = await _repository.CountProductsAsync(criteria, cancellationToken);
        var results = await _repository.GetProductsAsync(criteria, cancellationToken);
        var hasNextPage = results.Count > request.PageSize;
        var items = hasNextPage ? results.Take(request.PageSize).ToArray() : results;
        var nextCursor = hasNextPage
            ? new ProductCursor(items[^1].Name, items[^1].Id)
            : null;

        return new PagedResult<ProductDto>(
            items,
            request.Page,
            request.PageSize,
            totalCount,
            nextCursor);
    }

    /// <summary>
    /// Звіряє фільтри з характеристиками підкатегорії й нормалізує значення.
    /// Невідомий або нефільтровний ключ, нечисло для Number чи значення поза Options для Select — помилка валідації (400).
    /// </summary>
    private static Dictionary<string, string[]> ResolveFilters(
        SubcategoryDto subcategory,
        IReadOnlyDictionary<string, IReadOnlyList<string>>? requested)
    {
        var result = new Dictionary<string, string[]>();

        if (requested is null)
            return result;

        var failures = new List<ValidationFailure>();

        foreach (var (rawKey, rawValues) in requested)
        {
            var key = rawKey.Trim().ToLowerInvariant();
            var attribute = subcategory.Attributes.FirstOrDefault(a => a.IsFilterable && a.Key == key);

            if (attribute is null)
            {
                failures.Add(new ValidationFailure(
                    "Filters", $"Характеристика '{rawKey}' не існує або не підтримує фільтрацію."));
                continue;
            }

            var values = new List<string>();

            foreach (var rawValue in rawValues.Where(v => !string.IsNullOrWhiteSpace(v)))
            {
                var value = rawValue.Trim();

                if (attribute.Type == nameof(AttributeType.Number))
                {
                    if (!SpecificationAttribute.TryNormalizeNumber(value, out var number))
                    {
                        failures.Add(new ValidationFailure(
                            "Filters", $"Значення '{value}' для '{key}' має бути числом."));
                        continue;
                    }

                    value = number;
                }
                else if (attribute.Type == nameof(AttributeType.Select))
                {
                    var option = attribute.Options.FirstOrDefault(
                        o => string.Equals(o, value, StringComparison.OrdinalIgnoreCase));

                    if (option is null)
                    {
                        failures.Add(new ValidationFailure(
                            "Filters", $"Значення '{value}' не належить варіантам характеристики '{key}'."));
                        continue;
                    }

                    value = option;
                }

                values.Add(value);
            }

            if (values.Count == 0)
                continue;

            var merged = result.TryGetValue(key, out var existing)
                ? existing.Concat(values)
                : values;

            result[key] = merged.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        }

        if (failures.Count > 0)
            throw new ValidationException(failures);

        return result;
    }
}
