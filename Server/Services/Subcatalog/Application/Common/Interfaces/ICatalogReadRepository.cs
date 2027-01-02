using Subcatalog.Application.Products;
using Subcatalog.Application.Subcategories;

namespace Subcatalog.Application.Common.Interfaces;

/// <summary>
/// Read-модель каталогу. Реалізація — в Infrastructure (EF Core + Npgsql).
/// </summary>
public interface ICatalogReadRepository
{
    /// <summary>
    /// Активні підкатегорії категорії, відсортовані за SortOrder, разом з характеристиками (для побудови фільтрів).
    /// </summary>
    Task<IReadOnlyList<SubcategoryDto>> GetSubcategoriesByCategoryIdAsync(
        Guid categoryId,
        CancellationToken cancellationToken);

    /// <summary>Підкатегорія з характеристиками або null, якщо не існує.</summary>
    Task<SubcategoryDto?> GetSubcategoryByIdAsync(
        Guid subcategoryId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Товари підкатегорії. За відсутності курсора використовується Page (з 1); із курсором — keyset-пагінація.
    /// Сортування стабільне (Name, потім Id). Фільтри: між ключами — AND, між значеннями одного ключа — OR;
    /// текстові значення порівнюються без урахування регістру.
    /// </summary>
    Task<IReadOnlyList<ProductDto>> GetProductsAsync(
        ProductSearchCriteria criteria,
        CancellationToken cancellationToken);

    /// <summary>Загальна кількість товарів за тими самими умовами (Page/PageSize ігноруються).</summary>
    Task<int> CountProductsAsync(
        ProductSearchCriteria criteria,
        CancellationToken cancellationToken);
}
