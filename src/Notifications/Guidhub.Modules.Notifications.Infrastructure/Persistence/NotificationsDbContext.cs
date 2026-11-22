using Guidhub.Modules.Notifications.Application.Common;
using Guidhub.Modules.Notifications.Domain.Logs;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Notifications.Infrastructure.Persistence;

public sealed class NotificationsDbContext : DbContext, INotificationsDbContext
{
    public NotificationsDbContext(DbContextOptions<NotificationsDbContext> options) : base(options) { }

    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("notifications");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NotificationsDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
