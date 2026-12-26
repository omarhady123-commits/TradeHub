using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeHub.Models;

namespace TradeHub.Data.Configrations
{
    public class BusinessConfigrations : IEntityTypeConfiguration<Business>
    {
        public void Configure(EntityTypeBuilder<Business> builder)
        {
            builder.HasOne(b=>b.User)
                .WithOne(u=>u.Business)
                .HasForeignKey<Business>(b=>b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(b => b.CompanyName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(b => b.Address)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(b => b.Email)
                   .HasMaxLength(256)
                   .IsRequired();

            builder.Property(b => b.VerificationStatus)
           .HasConversion<string>()
           .HasMaxLength(20);

            builder.HasIndex(b => b.VerificationStatus);   

        }
    }
}
