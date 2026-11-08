using Guidhub.Modules.Accounts.Domain.Guides;
using Guidhub.Modules.Accounts.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Common;

public interface IAccountsDbContext
{
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<Guide> Guides { get; }
    DbSet<UserChild> UserChildren { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
