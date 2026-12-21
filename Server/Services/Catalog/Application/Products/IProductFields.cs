using Domain.Entities;
using FluentValidation;

namespace Application.Products;

public interface IProductFields
{
    string Name { get; }
    string? Description { get; }
    string? Keywords { get; }
    decimal Price { get; }
    string Currency { get; }
    int Stock { get; }
    Guid CategoryId { get; }
    Guid? SubcategoryId { get; }
    IReadOnlyList<string>? ImageUrls { get; }
}

/// <summary>Спільні правила для створення й редагування товару.</summary>
public abstract class ProductFieldsValidator<T> : AbstractValidator<T> where T : IProductFields
{
    protected ProductFieldsValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(3, 200);
        RuleFor(x => x.Description).MaximumLength(10_000);
        RuleFor(x => x.Keywords).MaximumLength(500);
        RuleFor(x => x.Price).GreaterThan(0).LessThanOrEqualTo(10_000_000m).PrecisionScale(18, 2, false);
        RuleFor(x => x.Currency).NotEmpty().Matches("^[A-Za-z]{3}$").WithMessage("Currency must be a 3-letter ISO code.");
        RuleFor(x => x.Stock).InclusiveBetween(0, 1_000_000);
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.SubcategoryId).NotEqual(Guid.Empty).When(x => x.SubcategoryId.HasValue);

        When(x => x.ImageUrls is not null, () =>
        {
            RuleFor(x => x.ImageUrls!).Must(l => l.Count <= Product.MaxImages)
                .WithMessage($"At most {Product.MaxImages} images are allowed.");
            RuleForEach(x => x.ImageUrls!)
                .MaximumLength(500)
                .Must(u => Uri.TryCreate(u, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                .WithMessage("Image URL must be an absolute http(s) URL.");
        });
    }
}
