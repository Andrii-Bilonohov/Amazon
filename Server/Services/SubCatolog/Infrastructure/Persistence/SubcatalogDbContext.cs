using Microsoft.EntityFrameworkCore;
using Subcatalog.Domain.Entities;

namespace Subcatalog.Infrastructure.Persistence;

public sealed class SubcatalogDbContext(DbContextOptions<SubcatalogDbContext> options) : DbContext(options)
{
    public DbSet<Subcategory> Subcategories => Set<Subcategory>();
    public DbSet<SpecificationAttribute> SpecificationAttributes => Set<SpecificationAttribute>();
    public DbSet<SubcategoryProduct> Products => Set<SubcategoryProduct>();
    public DbSet<ProductAttributeValue> ProductAttributeValues => Set<ProductAttributeValue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SubcatalogDbContext).Assembly);
    }
}