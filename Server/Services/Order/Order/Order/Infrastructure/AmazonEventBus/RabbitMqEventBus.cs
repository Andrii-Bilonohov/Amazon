using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using Order_main.Order.Application;
using Order_main.Order.Infrastructure;

namespace Amazon.EventBus;

public sealed class RabbitMqEventBus : IIntegrationEventBus, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly string _exchange;
    private readonly object _publishLock = new();

    public RabbitMqEventBus(IOptions<RabbitMqOptions> options)
    {
        var settings = options.Value;
        _exchange = settings.OrderExchange;
        var factory = new ConnectionFactory
        {
            HostName = settings.HostName,
            Port = settings.Port,
            UserName = settings.UserName,
            Password = settings.Password,
            VirtualHost = settings.VirtualHost,
            DispatchConsumersAsync = true,
            AutomaticRecoveryEnabled = true
        };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(_exchange, ExchangeType.Fanout, durable: true, autoDelete: false);
        _channel.ConfirmSelect();
    }

    public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken)
        where TEvent : class
    {
        cancellationToken.ThrowIfCancellationRequested();
        var body = JsonSerializer.SerializeToUtf8Bytes(integrationEvent);
        var properties = _channel.CreateBasicProperties();
        properties.ContentType = "application/json";
        properties.DeliveryMode = 2;
        properties.Type = typeof(TEvent).Name;

        lock (_publishLock)
        {
            _channel.BasicPublish(_exchange, routingKey: string.Empty, mandatory: false, basicProperties: properties, body: body);
            _channel.WaitForConfirmsOrDie();
        }

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel.Dispose();
        _connection.Dispose();
    }
}
