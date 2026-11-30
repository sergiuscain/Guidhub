using Guidhub.Modules.Notifications.Application.Common;
using Guidhub.Modules.Notifications.Domain.Logs;
using Guidhub.Shared.Events;
using MediatR;
using System.Text.Json;

namespace Guidhub.Modules.Notifications.Application.EventHandlers;

public sealed class GeographyChangeRequestReviewedNotificationHandler
    : INotificationHandler<GeographyChangeRequestReviewedEvent>
{
    private readonly INotificationsDbContext _db;

    public GeographyChangeRequestReviewedNotificationHandler(INotificationsDbContext db)
    {
        _db = db;
    }

    public async Task Handle(GeographyChangeRequestReviewedEvent notification, CancellationToken ct)
    {
        DateTime now = DateTime.UtcNow;

        _db.NotificationLogs.Add(new NotificationLog
        {
            Id = Guid.NewGuid(),
            UserId = notification.RequestedByUserId,
            Type = "GeographyChangeRequestReviewed",
            Payload = JsonSerializer.Serialize(notification),
            Channel = "Log",
            Status = NotificationStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        });

        await _db.SaveChangesAsync(ct);
    }
}
