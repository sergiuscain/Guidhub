using Guidhub.Modules.Notifications.Application.Common;
using Guidhub.Modules.Notifications.Domain.Logs;
using Guidhub.Shared.Events;
using MediatR;
using System.Text.Json;

namespace Guidhub.Modules.Notifications.Application.EventHandlers;

public sealed class BookingCreatedNotificationHandler
    : INotificationHandler<BookingCreatedEvent>
{
    private readonly INotificationsDbContext _db;

    public BookingCreatedNotificationHandler(INotificationsDbContext db)
    {
        _db = db;
    }

    public async Task Handle(BookingCreatedEvent notification, CancellationToken ct)
    {
        DateTime now = DateTime.UtcNow;

        // Гиду — «новая заявка»
        _db.NotificationLogs.Add(new NotificationLog
        {
            Id = Guid.NewGuid(),
            UserId = notification.GuideId,
            Type = "BookingCreated",
            Payload = JsonSerializer.Serialize(notification),
            Channel = "Log",
            Status = NotificationStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        });

        // Клиенту — «заявка отправлена»
        _db.NotificationLogs.Add(new NotificationLog
        {
            Id = Guid.NewGuid(),
            UserId = notification.ClientUserId,
            Type = "BookingCreated",
            Payload = JsonSerializer.Serialize(notification),
            Channel = "Log",
            Status = NotificationStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        });

        await _db.SaveChangesAsync(ct);
    }
}
