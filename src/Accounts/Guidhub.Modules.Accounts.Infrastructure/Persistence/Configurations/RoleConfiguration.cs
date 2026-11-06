using Guidhub.Modules.Accounts.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Accounts.Infrastructure.Persistence.Configurations;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.Name).IsUnique();
        builder.Property(x => x.DisplayName).HasMaxLength(64).IsRequired();

        builder.HasData(
            new Role { Id = 1, Name = "User", DisplayName = "Пользователь" },
            new Role { Id = 2, Name = "Guide", DisplayName = "Гид" },
            new Role { Id = 3, Name = "Moderator", DisplayName = "Модератор" },
            new Role { Id = 4, Name = "Admin", DisplayName = "Администратор" }
        );
    }
}
