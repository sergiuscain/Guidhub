using Guidhub.Modules.Geography.Domain.ChangeRequests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Geography.Infrastructure.Persistence.Configurations;

public sealed class GeographyChangeRequestConfiguration : IEntityTypeConfiguration<GeographyChangeRequest>
{
    public void Configure(EntityTypeBuilder<GeographyChangeRequest> builder)
    {
        builder.ToTable("geography_change_requests");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RequestedText).HasMaxLength(512).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(16);
    }
}
