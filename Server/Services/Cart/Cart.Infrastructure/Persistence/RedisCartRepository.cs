using System.Text.Json;
using Cart.Domain.Abstractions;
using Cart.Domain.Entities;
using StackExchange.Redis;

namespace Cart.Infrastructure.Persistence;

public sealed class RedisCartRepository(IConnectionMultiplexer redis) : ICartRepository
{
    internal sealed record Change(Domain.Entities.Cart Cart, bool Delete);

    private readonly Dictionary<Guid, RedisValue> _loaded = [];

    internal Change? Pending { get; private set; }

    public static string Key(Guid userId) => $"cart:{userId:N}";

    public async Task<Domain.Entities.Cart?> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var raw = await redis.GetDatabase().StringGetAsync(Key(userId));
        _loaded[userId] = raw;

        return raw.IsNull
            ? null
            : Domain.Entities.Cart.Restore(userId, JsonSerializer.Deserialize<List<CartItem>>(raw.ToString())!);
    }

    public void Add(Domain.Entities.Cart cart) => Pending = new(cart, false);
    public void Update(Domain.Entities.Cart cart) => Pending = new(cart, false);
    public void Remove(Domain.Entities.Cart cart) => Pending = new(cart, true);

    internal RedisValue Original(Guid userId) => _loaded.GetValueOrDefault(userId);

    internal void Reset()
    {
        Pending = null;
        _loaded.Clear();
    }
}
