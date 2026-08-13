using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Mapping;

public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.ToTable("SaleItems");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id).ValueGeneratedOnAdd();
        builder.Property(item => item.ProductId).IsRequired();
        builder.Property(item => item.ProductName).IsRequired().HasMaxLength(150);
        builder.Property(item => item.UnitPrice).HasPrecision(18, 2);
        builder.Property(item => item.DiscountPercentage).HasPrecision(5, 2);
        builder.Property(item => item.TotalAmount).HasPrecision(28, 2);
        builder.Ignore(item => item.DiscountAmount);
        builder.HasIndex(item => new { item.SaleId, item.ProductId }).IsUnique();
    }
}
