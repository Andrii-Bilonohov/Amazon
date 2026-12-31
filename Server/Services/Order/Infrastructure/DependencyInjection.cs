using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Order_main.Order.Application;
using Order_main.Order.Domain.Abstractions;
using Order_main.Order.Domain.IntegrationEvents;
using Persistence;
using RabbitMQ.Client;

namespace Order_main.Order.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("OrdersDb")
            ?? throw new InvalidOperationException("Connection string 'OrdersDb' is required.");
        var rabbitMqOptions = configuration.GetSection(RabbitMqOptions.SectionName).Get<RabbitMqOptions>() ?? new();

        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));
        services.AddDbContext<OrdersDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IIntegrationEventMapper, OrderIntegrationEventMapper>();
        services.AddScoped<OrderService>();
        services.AddHostedService<PaymentEventListener>();
        services.AddMassTransit(bus =>
        {
            bus.AddEntityFrameworkOutbox<OrdersDbContext>(outbox =>
            {
                outbox.UsePostgres();
                outbox.UseBusOutbox();
            });

            bus.UsingRabbitMq((_, rabbit) =>
            {
                rabbit.Host(rabbitMqOptions.HostName, checked((ushort)rabbitMqOptions.Port), rabbitMqOptions.VirtualHost, host =>
                {
                    host.Username(rabbitMqOptions.UserName);
                    host.Password(rabbitMqOptions.Password);
                });
                rabbit.Message<OrderPlacedIntegrationEvent>(message =>
                    message.SetEntityName(rabbitMqOptions.OrderExchange));
                rabbit.Publish<OrderPlacedIntegrationEvent>(publish =>
                    publish.ExchangeType = ExchangeType.Fanout);
            });
        });

        return services;
    }
}
