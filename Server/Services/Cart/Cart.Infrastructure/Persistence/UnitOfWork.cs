using System.Text.Json;
using Cart.Domain.Abstractions;
using ConcurrencyException = SharedKernel.Exceptions.ConcurrencyException;
using MassTransit;
using Persistence;
using SharedKernel.Exceptions;
using StackExchange.Redis;

namespace Cart.Infrastructure.Persistence;

public sealed class UnitOfWork(
    IConnectionMultiplexer redis,
    RedisCartRepository carts,
    CartOptions options,
    IIntegrationEventMapper mapper,
    IPublishEndpoint publishEndpoint) : IUnitOfWork
{
    public ICartRepository Carts => carts;

    public async Task CommitAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (carts.Pending is not { } change) return;

        try
        {
            var key = RedisCartRepository.Key(change.Cart.UserId);
            var original = carts.Original(change.Cart.UserId);

            // оптимістичне блокування: запис лише якщо значення не змінилося після читання
            var transaction = redis.GetDatabase().CreateTransaction();
            transaction.AddCondition(original.IsNull
                ? Condition.KeyNotExists(key)
                : Condition.StringEqual(key, original));

            _ = change.Delete
                ? (Task)transaction.KeyDeleteAsync(key)
                : transaction.StringSetAsync(key, JsonSerializer.Serialize(change.Cart.Items), options.Ttl);

            if (!await transaction.ExecuteAsync())
                throw new ConcurrencyException("Cart was modified concurrently.");

            foreach (var domainEvent in change.Cart.DomainEvents)
            {
                if (mapper.Map(domainEvent) is { } integrationEvent)
                    await publishEndpoint.Publish(integrationEvent, integrationEvent.GetType(), ct);
            }

            change.Cart.ClearDomainEvents();
        }
        finally
        {
            carts.Reset();
        }
    }
}
