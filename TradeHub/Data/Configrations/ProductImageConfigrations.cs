using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeHub.Models;

namespace TradeHub.Data.Configrations
{
    public class ProductImageConfigrations : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.Property(pi => pi.ImageUrl)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(pi => pi.DisplayOrder)
                .IsRequired();

            builder.Property(pi => pi.IsPrimary)
                .IsRequired();
        }
    }
}
