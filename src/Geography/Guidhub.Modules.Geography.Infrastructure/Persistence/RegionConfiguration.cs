using Guidhub.Modules.Geography.Domain.Regions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Geography.Infrastructure.Persistence.Configurations;

public sealed class RegionConfiguration : IEntityTypeConfiguration<Region>
{
    public void Configure(EntityTypeBuilder<Region> builder)
    {
        builder.ToTable("regions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.Property(x => x.NormalizedName).HasMaxLength(128).IsRequired();
        builder.HasIndex(x => new { x.CountryId, x.NormalizedName }).IsUnique();

        // Частичный уникальный индекс (Postgres специфично, EF это поддерживает)
        builder.HasIndex(x => new { x.CountryId, x.NormalizedName })
            .IsUnique()
            .HasFilter("\"IsActive\" = true");

        builder.HasOne(x => x.Country)
            .WithMany(c => c.Regions)
            .HasForeignKey(x => x.CountryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
