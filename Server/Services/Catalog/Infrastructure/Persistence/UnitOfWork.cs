using Domain.Abstractions;
using Infrastructure.Repositories;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly CatalogContext _context;
    private readonly ILoggerFactory _loggerFactory;

    private IProductRepository? _products;
    private ICategoryRepository? _categories;
    private IInventoryRepository? _inventory;

    public UnitOfWork(CatalogContext context, ILoggerFactory loggerFactory)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
    }

    public IProductRepository Products => _products ??= new ProductRepository(_context);
    public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);
    public IInventoryRepository Inventory => _inventory ??=
        new InventoryRepository(_context, _loggerFactory.CreateLogger<InventoryRepository>());

    public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
