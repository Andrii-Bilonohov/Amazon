using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Subcatalog.Domain.Entities;

namespace Subcatalog.Infrastructure.Persistence.Configurations;

public sealed class SubcategoryProductConfiguration : IEntityTypeConfiguration<SubcategoryProduct>
{
    public void Configure(EntityTypeBuilder<SubcategoryProduct> builder)
    {
        builder.ToTable("products");

        // Id — це Id товару з іншого сервісу, тому БД його не генерує.
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Name).HasMaxLength(300).IsRequired();
        builder.Property(p => p.Price).HasPrecision(18, 2);

        // Список товарів підкатегорії: фільтр за ціною та сортування за назвою.
        builder.HasIndex(p => new { p.SubcategoryId, p.Price });
        builder.HasIndex(p => new { p.SubcategoryId, p.Name });

        builder.HasOne<Subcategory>()
            .WithMany()
            .HasForeignKey(p => p.SubcategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Values)
            .WithOne()
            .HasForeignKey(v => v.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(p => p.Values).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}