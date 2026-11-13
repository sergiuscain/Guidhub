using Guidhub.Modules.Tours.Domain.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Tours.Infrastructure.Persistence.Configurations;

public sealed class EventPhotoConfiguration : IEntityTypeConfiguration<EventPhoto>
{
    public void Configure(EntityTypeBuilder<EventPhoto> builder)
    {
        builder.ToTable("event_photos");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Url).HasMaxLength(512).IsRequired();
    }
}
