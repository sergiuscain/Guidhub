using Guidhub.Modules.Geography.Domain.Locations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Geography.Infrastructure.Persistence.Configurations;

public sealed class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    // Детерминированный Guid для seed-данных.
    // Стабилен между запусками, не ломает HasData и EnsureCreated.
    private static Guid SeedGuid(int n)
    {
        return Guid.Parse($"00000000-0000-0000-0000-{n:D12}");
    }

    // Фиксированная дата для seed-данных (чтобы модель была детерминированной).
    private static readonly DateTime SeedDate = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("locations");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(256).IsRequired();
        builder.Property(x => x.NormalizedName).HasMaxLength(256).IsRequired();
        builder.Property(x => x.Description).HasColumnType("text");

        // Частичный уникальный индекс (Postgres специфично, EF это поддерживает)
        builder.HasIndex(x => new { x.CityId, x.NormalizedName })
            .IsUnique()
            .HasFilter("\"IsActive\" = true");

        builder.HasOne(x => x.City)
            .WithMany(r => r.Locations)
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
