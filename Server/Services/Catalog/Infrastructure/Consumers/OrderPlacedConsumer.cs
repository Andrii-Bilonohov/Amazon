using Application.Inventory;
using EventBus.OrdersEvents;
using MassTransit;
using MediatR;

namespace Infrastructure.Consumers;

/// <summary>Слухає OrderPlacedIntegration з RabbitMQ і списує залишки через MediatR-команду.</summary>
public sealed class OrderPlacedConsumer(ISender sender) : IConsumer<OrderPlacedIntegration>
{
    public async Task Consume(ConsumeContext<OrderPlacedIntegration> context)
    {
        var message = context.Message;
        var items = message.Items.Select(i => new OrderLineItem(i.ProductId, i.Quantity)).ToList();

        var response = await sender.Send(new ProcessOrderPlacedCommand(message.OrderId, items), context.CancellationToken);

        // Failure → виняток, щоб спрацював retry і далі error-черга (повідомлення не губиться мовчки)
        if (!response.IsSuccess)
            throw new InvalidOperationException($"Failed to process order {message.OrderId}: {response.Error}");
    }
}
