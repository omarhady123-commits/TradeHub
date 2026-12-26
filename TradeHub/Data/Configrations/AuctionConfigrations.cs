using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeHub.Models;

namespace TradeHub.Data.Configrations
{
    public class AuctionConfigrations : IEntityTypeConfiguration<Auction>
    {
        public void Configure(EntityTypeBuilder<Auction> builder)
        {
            builder.Property(a=>a.CurrentPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(a=>a.Quantity)
                .IsRequired();

            builder.HasOne(a=>a.Product)
                .WithMany(p=>p.Auctions)
                .HasForeignKey(a=>a.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a=>a.StartTime)
                .IsRequired();

            builder.Property(a=>a.EndTime)
                .IsRequired();

            builder.Property(a=>a.StartingPrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(a => a.MinimumBidIncrement)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(a => a.ReservePrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(a=>a.AuctionStatus)
                .IsRequired()
                .HasConversion<string>();

            builder.HasMany(a=>a.Bids)
                .WithOne(b=>b.Auction)
                .HasForeignKey(b=>b.AuctionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a=>a.Order)
                .WithOne(o=>o.Auction)
                .HasForeignKey<Order>(o=>o.AuctionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
