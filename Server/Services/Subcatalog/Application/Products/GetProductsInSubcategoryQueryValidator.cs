using FluentValidation;

namespace Subcatalog.Application.Products;

public sealed class GetProductsInSubcategoryQueryValidator : AbstractValidator<GetProductsInSubcategoryQuery>
{
    public GetProductsInSubcategoryQueryValidator()
    {
        RuleFor(x => x.SubcategoryId)
            .NotEmpty().WithMessage("SubcategoryId не може бути порожнім.");

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page має бути не менше 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("PageSize має бути від 1 до 100.");

        RuleFor(x => x.AfterName)
            .MaximumLength(300).WithMessage("AfterName не може бути довшим за 300 символів.")
            .NotEmpty().When(x => x.AfterName is not null);

        RuleFor(x => x.AfterId)
            .NotEmpty().When(x => x.AfterId.HasValue);

        RuleFor(x => x)
            .Must(query => (query.AfterName is null) == (query.AfterId is null))
            .WithMessage("AfterName і AfterId потрібно передавати разом.");

        RuleFor(x => x.Search)
            .MaximumLength(200).WithMessage("Search не може бути довшим за 200 символів.");

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0m).WithMessage("Ціна не може бути від’ємною.");

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0m).WithMessage("Ціна не може бути від’ємною.");

        RuleFor(x => x.MaxPrice)
            .Must((query, maxPrice) => query.MinPrice is null || maxPrice is null || query.MinPrice <= maxPrice)
            .WithMessage("MinPrice не може бути більшою за MaxPrice.");

        RuleFor(x => x.Filters)
            .Must(filters => filters is null
                || filters.All(f => !string.IsNullOrWhiteSpace(f.Key) && f.Value is not null))
            .WithMessage("Ключі фільтрів не можуть бути порожніми.");
    }
}
