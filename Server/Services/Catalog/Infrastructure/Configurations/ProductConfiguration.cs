using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Slug).IsRequired().HasMaxLength(120);
        builder.Property(x => x.Description).HasMaxLength(10_000);
        builder.Property(x => x.Keywords).HasMaxLength(500);
        builder.Property(x => x.Price).HasPrecision(18, 2);
        builder.Property(x => x.Currency).IsRequired().HasMaxLength(3);

        // список URL зображень зберігається як PostgreSQL text[] через backing-field
        builder.Ignore(x => x.ImageUrls);
        builder.Ignore(x => x.IsAvailable);
        builder.Property<List<string>>("_imageUrls")
            .HasColumnName("ImageUrls")
            .IsRequired();

        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => new { x.CategoryId, x.IsActive, x.Stock });
        builder.HasIndex(x => x.SubcategoryId);
        builder.HasIndex(x => x.SalesCount);

        // trigram-індекси для ILIKE '%слово%'
        builder.HasIndex(x => x.Name)
            .HasMethod("gin").HasOperators("gin_trgm_ops")
            .HasDatabaseName("IX_Products_Name_trgm");
        builder.HasIndex(x => x.Keywords)
            .HasMethod("gin").HasOperators("gin_trgm_ops")
            .HasDatabaseName("IX_Products_Keywords_trgm");

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
