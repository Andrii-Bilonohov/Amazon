using FluentValidation;

namespace Subcatalog.Application.Subcategories;

public sealed class GetSubcategoriesByCategoryIdQueryValidator : AbstractValidator<GetSubcategoriesByCategoryIdQuery>
{
    public GetSubcategoriesByCategoryIdQueryValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("CategoryId не може бути порожнім.");
    }
}
