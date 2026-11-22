using Guidhub.Modules.Admin.Application.Common;
using Guidhub.Modules.Admin.Domain.Audit;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Admin.Infrastructure.Persistence;

public sealed class AdminDbContext : DbContext, IAdminDbContext
{
    public AdminDbContext(DbContextOptions<AdminDbContext> options) : base(options) { }

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("admin");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AdminDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
