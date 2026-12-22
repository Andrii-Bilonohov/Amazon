using Persistence;
using SharedKernel.Domain;

namespace Cart.Infrastructure.Messaging;

/// Усі події Cart поки внутрішні: за ТЗ Cart нічого не публікує іншим сервісам.
/// Для нової інтеграційної події додайте гілку switch і збережіть EventId та OccurredOn.
public sealed class IntegrationEventMapper : IIntegrationEventMapper
{
    public object? Map(IDomainEvent domainEvent) => domainEvent switch
    {
        _ => null
    };
}
