using Guidhub.Modules.Geography.Domain.Cities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Geography.Infrastructure.Persistence.Configurations;

public sealed class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("cities");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.Property(x => x.NormalizedName).HasMaxLength(128).IsRequired();
        builder.HasIndex(x => new { x.RegionId, x.NormalizedName }).IsUnique();

        // Частичный уникальный индекс (Postgres специфично, EF это поддерживает)
        builder.HasIndex(x => new { x.RegionId, x.NormalizedName })
            .IsUnique()
            .HasFilter("\"IsActive\" = true");

        builder.HasOne(x => x.Region)
            .WithMany(r => r.Cities)
            .HasForeignKey(x => x.RegionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
