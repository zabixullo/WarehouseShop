using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WSS.Domain;

namespace WSS.Infrastructure.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Category).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.SubCategory).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.Material).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Price).HasPrecision(10, 2);
        builder.Property(p => p.Quantity).IsRequired();
        builder.Property(p => p.Color).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Supplier).IsRequired().HasMaxLength(100);

        builder.HasData(SeedData.Products);
    }
}
