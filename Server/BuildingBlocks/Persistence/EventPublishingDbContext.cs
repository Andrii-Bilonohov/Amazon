using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Domain;

namespace Persistence;

public abstract class EventPublishingDbContext : DbContext
{
    private readonly IServiceProvider _serviceProvider;

    protected EventPublishingDbContext(DbContextOptions options, IServiceProvider serviceProvider)
        : base(options)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.IgnoreDomainEvents();
        builder.AddInboxStateEntity();
        builder.AddTransactionalOutboxEntities();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var aggregates = ChangeTracker.Entries<AggregateRoot>()
            .Select(e => e.Entity)
            .Where(a => a.DomainEvents.Count > 0)
            .ToList();

        if (aggregates.Count > 0)
        {
            var mapper = _serviceProvider.GetRequiredService<IIntegrationEventMapper>();
            var publishEndpoint = _serviceProvider.GetRequiredService<IPublishEndpoint>();

            foreach (var domainEvent in aggregates.SelectMany(a => a.DomainEvents))
            {
                var integrationEvent = mapper.Map(domainEvent);
                if (integrationEvent is not null)
                    await publishEndpoint.Publish(integrationEvent, integrationEvent.GetType(), ct);
            }
        }

        var result = await base.SaveChangesAsync(ct);

        aggregates.ForEach(a => a.ClearDomainEvents());
        return result;
    }

    public override int SaveChanges() =>
        throw new NotSupportedException("Use SaveChangesAsync: domain events are published asynchronously.");
}