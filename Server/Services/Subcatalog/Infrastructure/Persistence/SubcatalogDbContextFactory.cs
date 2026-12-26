using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Subcatalog.Infrastructure.Persistence;

public sealed class SubcatalogDbContextFactory : IDesignTimeDbContextFactory<SubcatalogDbContext>
{
    public const string ConnectionVariable = "ConnectionString__Subcatalog";
    public const string ConfigurationKey = "ConnectionString:Subcatalog";

    public SubcatalogDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(ConnectionVariable);

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                $"Задайте змінну оточення {ConnectionVariable} (рядок підключення до Postgres).");

        var options = new DbContextOptionsBuilder<SubcatalogDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new SubcatalogDbContext(options);
    }
}