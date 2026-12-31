using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Order_main.Order.Application;

namespace Order_main.Order.Infrastructure;

public sealed record PaymentSucceededIntegrationEvent(Guid OrderId);
public sealed record PaymentFailedIntegrationEvent(Guid OrderId, string? Reason);

public sealed class PaymentEventListener(
    IOptions<RabbitMqOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<PaymentEventListener> logger) : BackgroundService
{
    private const string QueueName = "order-payment-events";
    private IConnection? _connection;
    private IChannel? _channel;

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var factory = new ConnectionFactory
        {
            HostName = settings.HostName,
            Port = settings.Port,
            UserName = settings.UserName,
            Password = settings.Password,
            VirtualHost = settings.VirtualHost,
            AutomaticRecoveryEnabled = true
        };
        _connection = await factory.CreateConnectionAsync(cancellationToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);
        await _channel.ExchangeDeclareAsync(settings.PaymentExchange, ExchangeType.Topic, durable: true, autoDelete: false);
        await _channel.QueueDeclareAsync(QueueName, durable: true, exclusive: false, autoDelete: false);
        await _channel.QueueBindAsync(QueueName, settings.PaymentExchange, "payment.succeeded");
        await _channel.QueueBindAsync(QueueName, settings.PaymentExchange, "payment.failed");
        await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += HandleMessageAsync;
        await _channel.BasicConsumeAsync(QueueName, autoAck: false, consumer);
        await base.StartAsync(cancellationToken);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.Delay(Timeout.Infinite, stoppingToken);

    private async Task HandleMessageAsync(object sender, BasicDeliverEventArgs eventArgs)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var service = scope.ServiceProvider.GetRequiredService<OrderService>();
            var routingKey = eventArgs.RoutingKey;
            if (routingKey == "payment.succeeded")
            {
                var paymentEvent = JsonSerializer.Deserialize<PaymentSucceededIntegrationEvent>(eventArgs.Body.Span)
                    ?? throw new JsonException("Payment success event was empty.");
                await service.HandlePaymentSucceededAsync(paymentEvent.OrderId, CancellationToken.None);
            }
            else if (routingKey == "payment.failed")
            {
                var paymentEvent = JsonSerializer.Deserialize<PaymentFailedIntegrationEvent>(eventArgs.Body.Span)
                    ?? throw new JsonException("Payment failure event was empty.");
                await service.HandlePaymentFailedAsync(paymentEvent.OrderId, CancellationToken.None);
            }
            else
            {
                throw new InvalidOperationException($"Unsupported payment event routing key '{routingKey}'.");
            }

            if (_channel is not null)
            {
                await _channel.BasicAckAsync(eventArgs.DeliveryTag, multiple: false);
            }
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to process payment event {RoutingKey}.", eventArgs.RoutingKey);
            if (_channel is not null)
            {
                await _channel.BasicNackAsync(eventArgs.DeliveryTag, multiple: false, requeue: false);
            }
        }
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}
