using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Subcatalog.Domain.Entities;

namespace Subcatalog.Infrastructure.Persistence.Configurations;

public sealed class SubcategoryConfiguration : IEntityTypeConfiguration<Subcategory>
{
    public void Configure(EntityTypeBuilder<Subcategory> builder)
    {
        builder.ToTable("subcategories");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.CategoryId).IsRequired();
        builder.Property(s => s.Name).HasMaxLength(200).IsRequired();
        builder.Property(s => s.Slug).HasMaxLength(200).IsRequired();

        // Активний slug унікальний у межах категорії; для пошуку використовується той самий складений індекс.
        builder.HasIndex(s => new { s.CategoryId, s.Slug })
            .IsUnique()
            .HasFilter("\"IsActive\" = TRUE");

        builder.HasMany(s => s.Attributes)
            .WithOne()
            .HasForeignKey(a => a.SubcategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(s => s.Attributes).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}