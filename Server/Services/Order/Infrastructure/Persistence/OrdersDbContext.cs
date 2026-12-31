using Microsoft.EntityFrameworkCore;
using OrderAggregate = Order_main.Order.Domain.Order;
using Persistence;

namespace Order_main.Order.Infrastructure;

public sealed class OrdersDbContext(
    DbContextOptions<OrdersDbContext> options,
    IServiceProvider serviceProvider) : EventPublishingDbContext(options, serviceProvider)
{
    public DbSet<OrderAggregate> Orders => Set<OrderAggregate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var order = modelBuilder.Entity<OrderAggregate>();
        order.ToTable("orders");
        order.HasKey(value => value.Id);
        order.Property(value => value.CustomerId).IsRequired();
        order.Property(value => value.CreatedAt).IsRequired();
        order.Property(value => value.UpdatedAt).IsRequired();
        order.Property(value => value.IsDeleted).IsRequired();
        order.Property(value => value.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        order.Ignore(value => value.TotalAmount);
        order.HasIndex(value => new { value.CustomerId, value.CreatedAt });

        order.OwnsOne(value => value.ShippingAddress, address =>
        {
            address.Property(value => value.City).HasColumnName("shipping_city").HasMaxLength(120).IsRequired();
            address.Property(value => value.Street).HasColumnName("shipping_street").HasMaxLength(200).IsRequired();
            address.Property(value => value.PostOffice).HasColumnName("shipping_post_office").HasMaxLength(120).IsRequired();
        });
        order.Navigation(value => value.ShippingAddress).IsRequired();

        order.OwnsMany(value => value.Items, item =>
        {
            item.ToTable("order_items");
            item.WithOwner().HasForeignKey("OrderId");
            item.HasKey(value => value.Id);
            item.Property(value => value.Id).ValueGeneratedNever();
            item.Property(value => value.ProductId).IsRequired();
            item.Property(value => value.ProductName).HasMaxLength(200).IsRequired();
            item.Property(value => value.Quantity).IsRequired();
            item.Property(value => value.UnitPrice).HasPrecision(18, 2).IsRequired();
            item.Ignore(value => value.LineTotal);
        });
        order.Navigation(value => value.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
