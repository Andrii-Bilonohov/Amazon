using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Subcatalog.Infrastructure.Persistence;

public static class SubcatalogDatabaseExtensions
{
    public static async Task MigrateSubcatalogDatabaseAsync(
        this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);

        await using var scope = serviceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<SubcatalogDbContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
