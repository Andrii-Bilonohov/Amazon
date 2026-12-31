using Cart.Domain.Abstractions;
using Cart.Infrastructure.Messaging;
using Cart.Infrastructure.Messaging.Consumers;
using Cart.Infrastructure.Persistence;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence;
using StackExchange.Redis;

namespace Cart.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCartInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var redis = configuration["ConnectionStrings:Redis"] ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redis));

        var days = int.TryParse(configuration["Cart:TtlDays"], out var value) && value > 0 ? value : 30;
        services.AddSingleton(new CartOptions(TimeSpan.FromDays(days)));

        services.AddScoped<RedisCartRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IProductProjectionRepository, RedisProductProjectionRepository>();
        services.AddSingleton<IIntegrationEventMapper, IntegrationEventMapper>();

        var orderExchange = configuration["RabbitMq:OrderExchange"] ?? "order.events";

        services.AddMassTransit(x =>
        {
            x.AddConsumer<OrderPlacedConsumer>();
            x.AddConsumer<ProductChangedConsumer>();
            x.AddConsumer<ProductDeletedConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RABBITMQ_HOST"] ?? "localhost", "/", h =>
                {
                    h.Username(configuration["RABBITMQ_USER"]!);
                    h.Password(configuration["RABBITMQ_PASSWORD"]!);
                });

                // Order публікує сирий JSON у fanout-exchange (як читає Catalog)
                cfg.ReceiveEndpoint("cart.order-placed", e =>
                {
                    e.ConfigureConsumeTopology = false;
                    e.Bind(orderExchange, b =>
                    {
                        b.ExchangeType = "fanout";
                        b.Durable = true;
                        b.AutoDelete = false;
                    });
                    e.UseRawJsonDeserializer();
                    e.UseMessageRetry(r => r.Interval(5, TimeSpan.FromSeconds(2)));
                    e.ConfigureConsumer<OrderPlacedConsumer>(context);
                });

                cfg.ReceiveEndpoint("cart.products", e =>
                {
                    e.UseMessageRetry(r => r.Interval(5, TimeSpan.FromSeconds(1)));
                    e.ConfigureConsumer<ProductChangedConsumer>(context);
                    e.ConfigureConsumer<ProductDeletedConsumer>(context);
                });
            });
        });

        return services;
    }
}
