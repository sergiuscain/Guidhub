using Guidhub.Modules.Notifications.Domain.Logs;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Notifications.Application.Common;

public interface INotificationsDbContext
{
    DbSet<NotificationLog> NotificationLogs { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
