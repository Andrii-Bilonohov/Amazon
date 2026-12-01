using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Subcatalog.Domain.Entities;

namespace Subcatalog.Infrastructure.Persistence.Configurations;

public sealed class SpecificationAttributeConfiguration : IEntityTypeConfiguration<SpecificationAttribute>
{
    public void Configure(EntityTypeBuilder<SpecificationAttribute> builder)
    {
        builder.ToTable("specification_attributes");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.Key).HasMaxLength(64).IsRequired();
        builder.Property(a => a.Name).HasMaxLength(200).IsRequired();
        builder.Property(a => a.Type).HasConversion<string>().HasMaxLength(20).IsRequired();

        // Options у Domain тільки для читання; в БД зберігаємо приватне поле _options як масив text[].
        builder.Ignore(a => a.Options);
        builder.Property<List<string>>("_options").HasColumnName("Options").IsRequired();

        builder.HasIndex(a => new { a.SubcategoryId, a.Key }).IsUnique();
    }
}