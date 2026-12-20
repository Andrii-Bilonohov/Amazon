using Domain.Entities;
using Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Infrastructure.Persistence;

/// <summary>
/// Публікація подій (доменні → інтеграційні → outbox) та ignore DomainEvents робить базовий
/// <see cref="EventPublishingDbContext"/>. Мапінг подій — <c>Infrastructure.Messaging.IntegrationEventMapper</c>.
/// </summary>
public class CatalogContext : EventPublishingDbContext
{
    public CatalogContext(DbContextOptions<CatalogContext> options, IServiceProvider serviceProvider)
        : base(options, serviceProvider)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasPostgresExtension("pg_trgm"); // швидкий ILIKE-пошук по назві та ключових словах

        builder.ApplyConfiguration(new CategoryConfiguration());
        builder.ApplyConfiguration(new ProductConfiguration());
        builder.ApplyConfiguration(new ProcessedOrderConfiguration());

        // base викликаємо ПІСЛЯ реєстрації сутностей: він ігнорує DomainEvents у всіх AggregateRoot
        // та додає таблиці inbox/outbox MassTransit
        base.OnModelCreating(builder);
    }
}
