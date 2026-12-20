using System.Text.Json.Serialization;
using Application.DTOs.Responses;
using Application.Mappers;
using Domain.Abstractions;
using FluentValidation;
using MediatR;
using SharedKernel.Responses;

namespace Application.Categories.Commands;

public record UpdateCategoryCommand(string Name, int SortOrder = 0, string? ImageUrl = null)
    : IRequest<ItemResponse<CategoryResponse>>
{
    /// <summary>Береться з маршруту, а не з тіла запиту.</summary>
    [JsonIgnore] public Guid Id { get; init; }
}

public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().Length(2, 100);
        RuleFor(x => x.SortOrder).InclusiveBetween(0, 10_000);
        RuleFor(x => x.ImageUrl).MaximumLength(500)
            .Must(u => Uri.TryCreate(u, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            .When(x => !string.IsNullOrEmpty(x.ImageUrl))
            .WithMessage("ImageUrl must be an absolute http(s) URL.");
    }
}

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, ItemResponse<CategoryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ItemResponse<CategoryResponse>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Id, cancellationToken);
        if (category is null) return ItemResponse<CategoryResponse>.Failure("Category not found");

        category.Update(request.Name, request.SortOrder, request.ImageUrl);
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.CommitAsync(cancellationToken);

        return ItemResponse<CategoryResponse>.Success(CatalogMapper.ToResponse(category));
    }
}
