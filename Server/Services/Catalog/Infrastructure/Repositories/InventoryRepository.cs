using Domain.Abstractions;
using Domain.Exceptions;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly CatalogContext _context;
    private readonly ILogger<InventoryRepository> _logger;

    public InventoryRepository(CatalogContext context, ILogger<InventoryRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<bool> DeductAsync(
        Guid orderId, IReadOnlyList<StockDeduction> items, CancellationToken cancellationToken = default)
    {
        // Якщо ми вже всередині транзакції MassTransit outbox — приєднуємось до неї, інакше відкриваємо власну.
        await using var ownedTransaction = _context.Database.CurrentTransaction is null
            ? await _context.Database.BeginTransactionAsync(cancellationToken)
            : null;

        if (await _context.Set<ProcessedOrder>().AnyAsync(o => o.OrderId == orderId, cancellationToken))
        {
            _logger.LogInformation("Order {OrderId} already processed, skipping.", orderId);
            return false;
        }

        var now = DateTime.UtcNow;
        foreach (var item in items)
        {
            var productId = item.ProductId;
            var quantity = item.Quantity;

            // Атомарне списання одним UPDATE; умова Stock >= quantity захищає від мінусу при паралельних подіях.
            var affected = await _context.Products
                .Where(p => p.Id == productId && p.Stock >= quantity)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.Stock, p => p.Stock - quantity)
                    .SetProperty(p => p.SalesCount, p => p.SalesCount + quantity)
                    .SetProperty(p => p.UpdatedAt, now), cancellationToken);

            if (affected == 0)
            {
                // вихід без Commit → відкат усіх попередніх позицій цього замовлення
                _logger.LogError(
                    "Cannot deduct {Quantity} of product {ProductId} for order {OrderId}: not found or insufficient stock.",
                    quantity, productId, orderId);
                throw new InsufficientStockException(productId, quantity);
            }
        }

        // Залишок змінено в обхід доменної моделі → піднімаємо ProductUpdated, щоб SubCatalog дізнався про нову наявність.
        var ids = items.Select(i => i.ProductId).ToList();
        var changed = await _context.Products.Where(p => ids.Contains(p.Id)).ToListAsync(cancellationToken);
        foreach (var product in changed) product.MarkUpdated();

        _context.Set<ProcessedOrder>().Add(new ProcessedOrder { OrderId = orderId, ProcessedAt = now });
        await _context.SaveChangesAsync(cancellationToken); // події + outbox + журнал — атомарно

        if (ownedTransaction is not null) await ownedTransaction.CommitAsync(cancellationToken);
        return true;
    }
}
