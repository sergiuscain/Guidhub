using Guidhub.Modules.Bookings.Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Bookings.Infrastructure.Persistence.Configurations;

public sealed class BookingChildConfiguration : IEntityTypeConfiguration<BookingChild>
{
    public void Configure(EntityTypeBuilder<BookingChild> builder)
    {
        builder.ToTable("booking_children");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FullName).HasMaxLength(256).IsRequired();
    }
}
