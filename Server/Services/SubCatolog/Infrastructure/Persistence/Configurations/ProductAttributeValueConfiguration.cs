using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Subcatalog.Domain.Entities;

namespace Subcatalog.Infrastructure.Persistence.Configurations;

public sealed class ProductAttributeValueConfiguration : IEntityTypeConfiguration<ProductAttributeValue>
{
    public void Configure(EntityTypeBuilder<ProductAttributeValue> builder)
    {
        builder.ToTable("product_attribute_values");

        // Один товар має не більше одного значення на характеристику.
        builder.HasKey(v => new { v.ProductId, v.AttributeId });

        builder.Property(v => v.AttributeKey).HasMaxLength(64).IsRequired();
        builder.Property(v => v.Value).HasMaxLength(500).IsRequired();

        // Фільтрація йде за ключем характеристики і значенням (brand = Samsung).
        builder.HasIndex(v => new { v.AttributeKey, v.Value });

        builder.HasOne<SpecificationAttribute>()
            .WithMany()
            .HasForeignKey(v => v.AttributeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}