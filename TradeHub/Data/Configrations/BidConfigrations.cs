using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeHub.Models;

namespace TradeHub.Data.Configrations
{
    public class BidConfigrations : IEntityTypeConfiguration<Bid>
    {
        public void Configure(EntityTypeBuilder<Bid> builder)
        {
            builder.Property(b => b.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.HasOne(b => b.User)
                .WithMany(u => u.Bids)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(b=>b.Amount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.HasIndex(b=> new {b.AuctionId, b.Amount})
                .IsUnique();

        }
    }
}
