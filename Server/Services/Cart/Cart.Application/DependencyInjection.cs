using Cart.Application.Abstractions;
using Cart.Application.Commands;
using Cart.Application.IntegrationEventHandlers;
using Cart.Application.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace Cart.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCartApplication(this IServiceCollection services)
    {
        services.AddScoped<CartCommandExecutor>();
        services.AddScoped<GetCartHandler>();
        services.AddScoped<AddCartItemHandler>();
        services.AddScoped<UpdateCartItemHandler>();
        services.AddScoped<RemoveCartItemHandler>();
        services.AddScoped<OrderPlacedIntegrationEventHandler>();
        return services;
    }
}
