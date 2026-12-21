using Domain.Abstractions;
using FluentValidation;
using MediatR;
using SharedKernel.Responses;

namespace Application.Inventory;

public record OrderLineItem(Guid ProductId, int Quantity);

/// <summary>Списання залишків після OrderPlacedIntegration (викликається consumer-ом з RabbitMQ).</summary>
public record ProcessOrderPlacedCommand(Guid OrderId, IReadOnlyList<OrderLineItem> Items) : IRequest<InfoResponse>;

public class ProcessOrderPlacedCommandValidator : AbstractValidator<ProcessOrderPlacedCommand>
{
    public ProcessOrderPlacedCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).ChildRules(i =>
        {
            i.RuleFor(x => x.ProductId).NotEmpty();
            i.RuleFor(x => x.Quantity).GreaterThan(0);
        });
    }
}

public class ProcessOrderPlacedCommandHandler : IRequestHandler<ProcessOrderPlacedCommand, InfoResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public ProcessOrderPlacedCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<InfoResponse> Handle(ProcessOrderPlacedCommand request, CancellationToken cancellationToken)
    {
        // однакові товари в різних рядках сумуємо
        var items = request.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new StockDeduction(g.Key, g.Sum(x => x.Quantity)))
            .ToList();

        var processed = await _unitOfWork.Inventory.DeductAsync(request.OrderId, items, cancellationToken);

        return InfoResponse.Success(processed
            ? $"Stock deducted for order {request.OrderId}"
            : $"Order {request.OrderId} was already processed");
    }
}
