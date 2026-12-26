using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeHub.Models;

namespace TradeHub.Data.Configrations
{
    public class ProductConfirations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p=>p.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(p => p.UnitPrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(p => p.StockQuantity)
                .IsRequired();

            builder.Property(p => p.Condition)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(p => p.IsAvailable)
                .IsRequired();

            builder.HasOne(p=>p.Category)
                .WithMany(c=>c.Products)
                .HasForeignKey(p=>p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p=> p.Seller)
                .WithMany(s=>s.Products)
                .HasForeignKey(p=>p.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p=>p.ProductImages)
                .WithOne(i=>i.Product)
                .HasForeignKey(i=>i.ProductId)
                .OnDelete(DeleteBehavior.Cascade);



            builder.HasIndex(p => new { p.IsAvailable, p.CategoryId });
        }
    }
}
