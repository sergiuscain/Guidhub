using Guidhub.Modules.Notifications.Application.Common;
using Guidhub.Modules.Notifications.Domain.Logs;
using Guidhub.Shared.Contracts.Bookings;
using Guidhub.Shared.Events;
using MediatR;
using System.Text.Json;

namespace Guidhub.Modules.Notifications.Application.EventHandlers;

public sealed class PaymentRefundRequiredNotificationHandler
    : INotificationHandler<PaymentRefundRequiredEvent>
{
    private readonly INotificationsDbContext _db;
    private readonly IMediator _mediator;

    public PaymentRefundRequiredNotificationHandler(INotificationsDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    public async Task Handle(PaymentRefundRequiredEvent notification, CancellationToken ct)
    {
        BookingParticipantsDto participants = await _mediator.Send(
            new GetBookingParticipantsQuery(notification.BookingId), ct);

        DateTime now = DateTime.UtcNow;

        // Гиду — «бронь отменена, верните деньги»
        _db.NotificationLogs.Add(new NotificationLog
        {
            Id = Guid.NewGuid(),
            UserId = participants.GuideId,
            Type = "PaymentRefundRequired",
            Payload = JsonSerializer.Serialize(notification),
            Channel = "Log",
            Status = NotificationStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        });

        await _db.SaveChangesAsync(ct);
    }
}
