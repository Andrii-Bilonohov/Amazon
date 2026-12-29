namespace Cart.Domain.Abstractions;

public interface IUnitOfWork
{
    ICartRepository Carts { get; }

    /// Кидає ConcurrencyException, якщо кошик змінили паралельно.
    Task CommitAsync(CancellationToken ct = default);
}
