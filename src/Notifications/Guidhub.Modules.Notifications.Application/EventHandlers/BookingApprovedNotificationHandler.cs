using System.Text.Json;
using Guidhub.Modules.Notifications.Application.Common;
using Guidhub.Modules.Notifications.Domain.Logs;
using Guidhub.Shared.Events;
using MediatR;

namespace Guidhub.Modules.Notifications.Application.EventHandlers;

public sealed class BookingApprovedNotificationHandler : INotificationHandler<BookingApprovedEvent>
{
    private readonly INotificationsDbContext _db;

    public BookingApprovedNotificationHandler(INotificationsDbContext db)
    {
        _db = db;
    }

    public async Task Handle(BookingApprovedEvent notification, CancellationToken ct)
    {
        var log = new NotificationLog
        {
            Id = Guid.NewGuid(),
            UserId = notification.ClientUserId, // Отправляем клиенту
            Type = "BookingApproved",
            Payload = JsonSerializer.Serialize(notification),
            Channel = "Log",
            Status = NotificationStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.NotificationLogs.Add(log);
        await _db.SaveChangesAsync(ct);

        Console.WriteLine($"[NOTIFICATION] BookingApproved logged for client {notification.ClientUserId}");
    }
}
