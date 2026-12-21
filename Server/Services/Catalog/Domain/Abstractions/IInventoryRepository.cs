namespace Domain.Abstractions;

public sealed record StockDeduction(Guid ProductId, int Quantity);

public interface IInventoryRepository
{
    /// <summary>
    /// Атомарно та ідемпотентно списує залишки за замовленням.
    /// Повертає false, якщо замовлення вже було оброблене (повторна доставка події).
    /// Кидає InsufficientStockException (з відкотом усієї транзакції), якщо будь-якої позиції не вистачає.
    /// </summary>
    Task<bool> DeductAsync(Guid orderId, IReadOnlyList<StockDeduction> items, CancellationToken cancellationToken = default);
}
