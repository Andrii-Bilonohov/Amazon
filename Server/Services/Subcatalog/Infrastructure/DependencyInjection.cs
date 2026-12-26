using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Subcatalog.Application.Common.Interfaces;
using Subcatalog.Infrastructure.Persistence;
using Subcatalog.Infrastructure.Repositories;

namespace Subcatalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration[SubcatalogDbContextFactory.ConfigurationKey];
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                $"Задайте змінну оточення {SubcatalogDbContextFactory.ConnectionVariable} (рядок підключення до Postgres).");

        return services.AddInfrastructure(connectionString);
    }

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<SubcatalogDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<ICatalogReadRepository, CatalogReadRepository>();

        return services;
    }
}
