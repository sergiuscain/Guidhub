using Guidhub.Modules.Slots.Domain.Slots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Slots.Infrastructure.Persistence.Configurations;

public sealed class SlotConfiguration : IEntityTypeConfiguration<Slot>
{
    public void Configure(EntityTypeBuilder<Slot> builder)
    {
        builder.ToTable("slots");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(16);

        builder.HasIndex(x => x.EventId);
        builder.HasIndex(x => x.GuideId);
        builder.HasIndex(x => x.StartsAt);
        builder.HasIndex(x => x.Status);
    }
}
