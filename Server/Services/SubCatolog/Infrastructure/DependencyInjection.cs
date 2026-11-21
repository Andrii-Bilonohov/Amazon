using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Subcatalog.Application.Common.Interfaces;
using Subcatalog.Infrastructure.Persistence;
using Subcatalog.Infrastructure.Repositories;

namespace Subcatalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<SubcatalogDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<ICatalogReadRepository, CatalogReadRepository>();

        return services;
    }
}