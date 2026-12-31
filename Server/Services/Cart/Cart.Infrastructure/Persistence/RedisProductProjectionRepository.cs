using System.Text.Json;
using Cart.Domain.Abstractions;
using Cart.Domain.Entities;
using SharedKernel.Exceptions;
using StackExchange.Redis;

namespace Cart.Infrastructure.Persistence;

/// Проєкції товарів без TTL: це копія даних Catalog, а не тимчасовий кошик.
public sealed class RedisProductProjectionRepository(IConnectionMultiplexer redis) : IProductProjectionRepository
{
    private static string Key(Guid id) => $"cart:product:{id:N}";

    public async Task<ProductProjection?> GetByIdAsync(Guid productId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Read(await redis.GetDatabase().StringGetAsync(Key(productId)));
    }

    public async Task<IReadOnlyDictionary<Guid, ProductProjection>> GetByIdsAsync(
        IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var keys = ids.Select(id => (RedisKey)Key(id)).ToArray();
        var values = await redis.GetDatabase().StringGetAsync(keys);
        return values.Select(Read).OfType<ProductProjection>().ToDictionary(p => p.ProductId);
    }

    public Task UpsertAsync(ProductProjection product, CancellationToken ct = default) =>
        WriteAsync(product.ProductId, product.UpdatedAtUtc, _ => product, ct);

    public Task MarkDeletedAsync(Guid productId, DateTime deletedAtUtc, CancellationToken ct = default) =>
        WriteAsync(productId, deletedAtUtc, current =>
            (current ?? new ProductProjection(productId, "", 0, "", 0, null, false, true, deletedAtUtc))
            with { IsDeleted = true, IsActive = false, UpdatedAtUtc = deletedAtUtc }, ct);

    private async Task WriteAsync(
        Guid id, DateTime occurredOn, Func<ProductProjection?, ProductProjection> next, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var db = redis.GetDatabase();
        var raw = await db.StringGetAsync(Key(id));
        var current = Read(raw);
        if (current is not null && current.UpdatedAtUtc > occurredOn) return;

        var transaction = db.CreateTransaction();
        transaction.AddCondition(raw.IsNull
            ? Condition.KeyNotExists(Key(id))
            : Condition.StringEqual(Key(id), raw));
        _ = transaction.StringSetAsync(Key(id), JsonSerializer.Serialize(next(current)));

        // consumer повторить обробку
        if (!await transaction.ExecuteAsync())
            throw new ConcurrencyException("Product projection was modified concurrently.");
    }

    private static ProductProjection? Read(RedisValue raw) =>
        raw.IsNull ? null : JsonSerializer.Deserialize<ProductProjection>(raw.ToString());
}
