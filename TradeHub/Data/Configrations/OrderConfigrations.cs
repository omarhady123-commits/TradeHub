using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeHub.Models;

namespace TradeHub.Data.Configrations
{
    public class OrderConfigrations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasOne(o => o.Seller)
                   .WithMany(u => u.SellerOrders)
                   .HasForeignKey(o => o.SellerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Buyer)
                     .WithMany(u => u.BuyerOrders)
                     .HasForeignKey(o => o.BuyerId)
                     .OnDelete(DeleteBehavior.Restrict);

            builder.Property(o => o.TotalAmount)
                     .IsRequired()
                     .HasColumnType("decimal(18,2)");

            builder.Property(o => o.Status)
                    .IsRequired()
                    .HasConversion<string>();

            builder.HasIndex(o=>o.AuctionId)
                .IsUnique()
                .HasFilter("[AuctionId] IS NOT NULL");

            builder.HasIndex(o => new { o.Status, o.CreatedAt });

        }
    }
}
