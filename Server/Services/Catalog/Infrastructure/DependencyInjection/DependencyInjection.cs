using System.Text;
using Application;
using Application.Behaviors;
using FluentValidation;
using Infrastructure.Consumers;
using Infrastructure.Messaging;
using Infrastructure.Persistence;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Persistence;

using DomainAbstractions = Domain.Abstractions;

namespace Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CatalogContext>(options =>
        {
            var connectionString = configuration["ConnectionString:Catalog"];
            options.UseNpgsql(connectionString);
        });

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.MapInboundClaims = false;

                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration["JWT:ISSUER"],
                    ValidateAudience = true,
                    ValidAudience = configuration["JWT:AUDIENCE"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["JWT:SECRET"]!)),
                    RoleClaimType = "role",
                    NameClaimType = "sub",
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(AssemblyReference.Assembly);
            cfg.AddOpenBehavior(typeof(ExceptionHandlingBehavior<,>)); // зовнішній
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));        // внутрішній
        });
        services.AddValidatorsFromAssembly(AssemblyReference.Assembly);

        // EventPublishingDbContext бере мапер із DI
        services.AddSingleton<IIntegrationEventMapper, IntegrationEventMapper>();

        var orderExchange = configuration["RabbitMq:OrderExchange"] ?? "order.events";

        services.AddMassTransit(x =>
        {
            // transactional outbox: події пишуться в БД разом зі змінами, а фоновий сервіс доставляє їх у RabbitMQ
            x.AddEntityFrameworkOutbox<CatalogContext>(o =>
            {
                o.UsePostgres();
                o.UseBusOutbox();
            });

            x.AddConsumer<OrderPlacedConsumer>();

            x.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host(configuration["RABBITMQ_HOST"] ?? "localhost", "/", h =>
                {
                    h.Username(configuration["RABBITMQ_USER"]!);
                    h.Password(configuration["RABBITMQ_PASSWORD"]!);
                });

                // Order публікує OrderPlaced сирим JSON (не MassTransit-конвертом) у fanout-exchange "order.events":
                // прив'язуємо власну чергу до нього й читаємо raw JSON.
                cfg.ReceiveEndpoint("catalog.order-placed", e =>
                {
                    e.ConfigureConsumeTopology = false;
                    e.Bind(orderExchange, b =>
                    {
                        b.ExchangeType = "fanout";
                        b.Durable = true;
                        b.AutoDelete = false;
                    });
                    e.UseRawJsonDeserializer();

                    // порядок важливий: retry зовні, outbox всередині — події, опубліковані під час обробки
                    // замовлення (ProductUpdated), потрапляють в outbox тієї ж транзакції
                    e.UseMessageRetry(r => r.Exponential(5,
                        TimeSpan.FromSeconds(1), TimeSpan.FromMinutes(1), TimeSpan.FromSeconds(5)));
                    e.UseEntityFrameworkOutbox<CatalogContext>(ctx);

                    e.ConfigureConsumer<OrderPlacedConsumer>(ctx);
                });
            });
        });

        services.AddScoped<DomainAbstractions.IUnitOfWork, UnitOfWork>();

        return services;
    }
}
