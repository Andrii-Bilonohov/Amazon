using Cart.Application.IntegrationEventHandlers;
using Cart.Domain.Abstractions;
using Cart.Domain.Entities;
using EventBus.CartEvents;
using EventBus.ProductsEvents;
using MassTransit;

namespace Cart.Infrastructure.Messaging.Consumers;

public sealed class OrderPlacedConsumer(OrderPlacedIntegrationEventHandler handler)
    : IConsumer<CartOrderPlacedIntegration>
{
    public Task Consume(ConsumeContext<CartOrderPlacedIntegration> context) =>
        handler.HandleAsync(context.Message, context.CancellationToken);
}

public sealed class ProductChangedConsumer(IProductProjectionRepository products)
    : IConsumer<ProductCreatedIntegration>, IConsumer<ProductUpdatedIntegration>
{
    public Task Consume(ConsumeContext<ProductCreatedIntegration> context) =>
        Save(context.Message.Product, context.Message.OccurredOn, context.CancellationToken);

    public Task Consume(ConsumeContext<ProductUpdatedIntegration> context) =>
        Save(context.Message.Product, context.Message.OccurredOn, context.CancellationToken);

    private Task Save(ProductData p, DateTime occurredOn, CancellationToken ct) =>
        products.UpsertAsync(new ProductProjection(p.ProductId, p.Name, p.Price, p.Currency, p.Stock,
            p.ImageUrls.FirstOrDefault(), p.IsActive, false, occurredOn), ct);
}

public sealed class ProductDeletedConsumer(IProductProjectionRepository products)
    : IConsumer<ProductDeletedIntegration>
{
    public Task Consume(ConsumeContext<ProductDeletedIntegration> context) =>
        products.MarkDeletedAsync(context.Message.ProductId, context.Message.OccurredOn, context.CancellationToken);
}
