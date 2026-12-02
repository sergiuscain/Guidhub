using Guidhub.Modules.Notifications.Application.Common;
using Guidhub.Modules.Notifications.Domain.Logs;
using Guidhub.Shared.Events;
using MediatR;
using System.Text.Json;

namespace Guidhub.Modules.Notifications.Application.EventHandlers;

public sealed class BookingRejectedNotificationHandler
    : INotificationHandler<BookingRejectedEvent>
{
    private readonly INotificationsDbContext _db;

    public BookingRejectedNotificationHandler(INotificationsDbContext db)
    {
        _db = db;
    }

    public async Task Handle(BookingRejectedEvent notification, CancellationToken ct)
    {
        DateTime now = DateTime.UtcNow;

        // Клиенту — «заявка отклонена» (с причиной)
        _db.NotificationLogs.Add(new NotificationLog
        {
            Id = Guid.NewGuid(),
            UserId = notification.ClientUserId,
            Type = "BookingRejected",
            Payload = JsonSerializer.Serialize(notification),
            Channel = "Log",
            Status = NotificationStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        });

        await _db.SaveChangesAsync(ct);
    }
}
