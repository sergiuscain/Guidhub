using Guidhub.Modules.Tours.Domain.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Tours.Infrastructure.Persistence.Configurations;

public sealed class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("events");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title).HasMaxLength(256).IsRequired();
        builder.Property(x => x.Description).HasColumnType("text").IsRequired();
        builder.Property(x => x.Price).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Currency).HasMaxLength(3).IsRequired();
        builder.Property(x => x.DeparturePoint).HasMaxLength(512).IsRequired();
        builder.Property(x => x.CoverPhotoUrl).HasMaxLength(512);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(16);
        builder.Property(x => x.PaymentType).HasConversion<string>().HasMaxLength(16);
        builder.Property(x => x.PrepaymentAmount).HasColumnType("decimal(18,2)");

        builder.HasIndex(x => x.GuideId);
        builder.HasIndex(x => x.CityId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.DeletedAt);

        builder.HasMany(x => x.Photos)
            .WithOne()
            .HasForeignKey(p => p.EventId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
