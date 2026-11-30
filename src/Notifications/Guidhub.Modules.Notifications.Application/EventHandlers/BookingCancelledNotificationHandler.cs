using Guidhub.Modules.Bookings.Application.Bookings.Queries.GetBookingParticipants;
using Guidhub.Modules.Notifications.Application.Common;
using Guidhub.Modules.Notifications.Domain.Logs;
using Guidhub.Shared.Events;
using MediatR;
using System.Text.Json;

namespace Guidhub.Modules.Notifications.Application.EventHandlers;

public sealed class BookingCancelledNotificationHandler
    : INotificationHandler<BookingCancelledEvent>
{
    private readonly INotificationsDbContext _db;
    private readonly IMediator _mediator;

    public BookingCancelledNotificationHandler(INotificationsDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    public async Task Handle(BookingCancelledEvent notification, CancellationToken ct)
    {
        BookingParticipantsDto participants = await _mediator.Send(
            new GetBookingParticipantsQuery(notification.BookingId), ct);

        DateTime now = DateTime.UtcNow;

        // Клиенту
        _db.NotificationLogs.Add(new NotificationLog
        {
            Id = Guid.NewGuid(),
            UserId = participants.ClientUserId,
            Type = "BookingCancelled",
            Payload = JsonSerializer.Serialize(notification),
            Channel = "Log",
            Status = NotificationStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        });

        // Гиду
        _db.NotificationLogs.Add(new NotificationLog
        {
            Id = Guid.NewGuid(),
            UserId = participants.GuideId,
            Type = "BookingCancelled",
            Payload = JsonSerializer.Serialize(notification),
            Channel = "Log",
            Status = NotificationStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        });

        await _db.SaveChangesAsync(ct);
    }
}
