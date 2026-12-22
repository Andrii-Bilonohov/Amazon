namespace Cart.Domain.Abstractions;

public interface ICartRepository
{
    Task<Entities.Cart?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    void Add(Entities.Cart cart);
    void Update(Entities.Cart cart);
    void Remove(Entities.Cart cart);
}
