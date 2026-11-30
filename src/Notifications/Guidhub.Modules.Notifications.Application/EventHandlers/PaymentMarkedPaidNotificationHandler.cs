using Guidhub.Modules.Bookings.Application.Bookings.Queries.GetBookingParticipants;
using Guidhub.Modules.Notifications.Application.Common;
using Guidhub.Modules.Notifications.Domain.Logs;
using Guidhub.Shared.Events;
using MediatR;
using System.Text.Json;

namespace Guidhub.Modules.Notifications.Application.EventHandlers;

public sealed class PaymentMarkedPaidNotificationHandler
    : INotificationHandler<PaymentMarkedPaidEvent>
{
    private readonly INotificationsDbContext _db;
    private readonly IMediator _mediator;

    public PaymentMarkedPaidNotificationHandler(INotificationsDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    public async Task Handle(PaymentMarkedPaidEvent notification, CancellationToken ct)
    {
        BookingParticipantsDto participants = await _mediator.Send(
            new GetBookingParticipantsQuery(notification.BookingId), ct);

        DateTime now = DateTime.UtcNow;

        _db.NotificationLogs.Add(new NotificationLog
        {
            Id = Guid.NewGuid(),
            UserId = participants.GuideId,
            Type = "PaymentMarkedPaid",
            Payload = JsonSerializer.Serialize(notification),
            Channel = "Log",
            Status = NotificationStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        });

        await _db.SaveChangesAsync(ct);
    }
}
