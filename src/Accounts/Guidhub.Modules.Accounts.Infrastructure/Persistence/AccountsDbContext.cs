using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Guides;
using Guidhub.Modules.Accounts.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Infrastructure.Persistence;

public sealed class AccountsDbContext : DbContext, IAccountsDbContext
{
    public AccountsDbContext(DbContextOptions<AccountsDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Guide> Guides => Set<Guide>();
    public DbSet<UserChild> UserChildren => Set<UserChild>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("accounts");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AccountsDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
