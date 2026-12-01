using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Npgsql.EntityFrameworkCore.PostgreSQL;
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

        builder.HasIndex(p => new { p.SubcategoryId, p.Price });
        builder.HasIndex(p => new { p.SubcategoryId, p.Name, p.Id });

        var attributes = builder.Property<Dictionary<string, string>>("_values")
            .HasColumnName("attributes")
            .HasColumnType("jsonb")
            .HasConversion(
                values => JsonSerializer.Serialize(values, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<Dictionary<string, string>>(json, (JsonSerializerOptions?)null)
                    ?? new Dictionary<string, string>(StringComparer.Ordinal));

        attributes.Metadata.SetValueComparer(new ValueComparer<Dictionary<string, string>>(
            (left, right) => JsonSerializer.Serialize(left, (JsonSerializerOptions?)null)
                == JsonSerializer.Serialize(right, (JsonSerializerOptions?)null),
            value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null).GetHashCode(),
            value => new Dictionary<string, string>(value, StringComparer.Ordinal)));

        builder.HasIndex("_values").HasMethod("gin");

        builder.HasOne<Subcategory>()
            .WithMany()
            .HasForeignKey(p => p.SubcategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(p => p.Values);
    }
}