using AlFarida.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlFarida.DAL.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(x => x.ProductID);
        builder.Property(x => x.Barcode).IsRequired().HasMaxLength(40);
        builder.Property(x => x.NameAr).IsRequired().HasMaxLength(120);
        builder.Property(x => x.CostPrice).HasPrecision(18, 2);
        builder.Property(x => x.SalePrice).HasPrecision(18, 2);
        builder.Ignore(x => x.IsLowStock);
        builder.Ignore(x => x.ProfitMargin);
    }
}