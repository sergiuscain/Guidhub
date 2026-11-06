using Guidhub.Modules.Accounts.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Accounts.Infrastructure.Persistence.Configurations;

public sealed class UserChildConfiguration : IEntityTypeConfiguration<UserChild>
{
    public void Configure(EntityTypeBuilder<UserChild> builder)
    {
        builder.ToTable("user_children");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FullName).HasMaxLength(256).IsRequired();
        builder.HasIndex(x => x.UserId);
    }
}
