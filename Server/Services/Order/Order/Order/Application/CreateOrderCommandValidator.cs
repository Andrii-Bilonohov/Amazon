using FluentValidation;

namespace Order_main.Order.Application;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(command => command.CustomerId).NotEmpty();
        RuleFor(command => command.City).NotEmpty().MaximumLength(120);
        RuleFor(command => command.Street).NotEmpty().MaximumLength(200);
        RuleFor(command => command.PostOffice).NotEmpty().MaximumLength(120);
        RuleFor(command => command.Items).NotEmpty();
        RuleForEach(command => command.Items).ChildRules(item =>
        {
            item.RuleFor(value => value.ProductId).NotEmpty();
            item.RuleFor(value => value.ProductName).NotEmpty().MaximumLength(200);
            item.RuleFor(value => value.Quantity).GreaterThan(0);
            item.RuleFor(value => value.UnitPrice).GreaterThan(0);
        });
    }
}
