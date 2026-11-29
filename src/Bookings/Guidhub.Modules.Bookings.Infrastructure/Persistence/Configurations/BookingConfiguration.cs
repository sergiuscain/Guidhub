using Guidhub.Modules.Bookings.Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Bookings.Infrastructure.Persistence.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("bookings");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.EventTitle).HasMaxLength(256).IsRequired();
        builder.Property(x => x.SlotStartTime).IsRequired();

        builder.Property(x => x.Phone).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(16);
        builder.Property(x => x.CancelledBy).HasConversion<string>().HasMaxLength(16);
        builder.Property(x => x.TotalPrice).HasColumnType("decimal(18,2)");
        builder.Property(x => x.AmountToPay).HasColumnType("decimal(18,2)");

        builder.HasIndex(x => x.SlotId);
        builder.HasIndex(x => x.ClientUserId);
        builder.HasIndex(x => x.GuideId);
        builder.HasIndex(x => x.Status);

        builder.HasMany(x => x.Children)
            .WithOne()
            .HasForeignKey(c => c.BookingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
