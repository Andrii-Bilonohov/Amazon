using Application.Common;
using Application.DTOs.Responses;
using Application.Mappers;
using Domain.Abstractions;
using Domain.Entities;
using FluentValidation;
using MediatR;
using SharedKernel.Responses;

namespace Application.Categories.Commands;

public record CreateCategoryCommand(string Name, int SortOrder = 0, string? ImageUrl = null)
    : IRequest<ItemResponse<CategoryResponse>>;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(2, 100);
        RuleFor(x => x.SortOrder).InclusiveBetween(0, 10_000);
        RuleFor(x => x.ImageUrl).MaximumLength(500)
            .Must(u => Uri.TryCreate(u, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            .When(x => !string.IsNullOrEmpty(x.ImageUrl))
            .WithMessage("ImageUrl must be an absolute http(s) URL.");
    }
}

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, ItemResponse<CategoryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ItemResponse<CategoryResponse>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var baseSlug = Slugifier.Slugify(request.Name);
        var slug = baseSlug;
        for (var i = 2; await _unitOfWork.Categories.SlugExistsAsync(slug, cancellationToken); i++)
            slug = $"{baseSlug}-{i}";

        var category = Category.Create(request.Name, slug, request.SortOrder, request.ImageUrl);
        _unitOfWork.Categories.Add(category);
        await _unitOfWork.CommitAsync(cancellationToken);

        return ItemResponse<CategoryResponse>.Success(CatalogMapper.ToResponse(category));
    }
}
