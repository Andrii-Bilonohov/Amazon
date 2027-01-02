using Microsoft.EntityFrameworkCore;
using SharedKernel.Domain;

namespace Persistence;

public static class ModelBuilderExtensions
{
    public static ModelBuilder IgnoreDomainEvents(this ModelBuilder builder)
    {
        var aggregateTypes = builder.Model.GetEntityTypes()
            .Where(t => typeof(AggregateRoot).IsAssignableFrom(t.ClrType))
            .Select(t => t.ClrType)
            .ToList();                       

        foreach (var type in aggregateTypes)
            builder.Entity(type).Ignore(nameof(AggregateRoot.DomainEvents));

        return builder;
    }
}