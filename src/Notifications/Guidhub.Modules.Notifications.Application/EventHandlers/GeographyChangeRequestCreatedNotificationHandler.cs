using Guidhub.Modules.Accounts.Application.Users.Queries.GetUserIdsByRole;
using Guidhub.Modules.Notifications.Application.Common;
using Guidhub.Modules.Notifications.Domain.Logs;
using Guidhub.Shared.Events;
using MediatR;
using System.Text.Json;

namespace Guidhub.Modules.Notifications.Application.EventHandlers;

public sealed class GeographyChangeRequestCreatedNotificationHandler
    : INotificationHandler<GeographyChangeRequestCreatedEvent>
{
    private readonly INotificationsDbContext _db;
    private readonly IMediator _mediator;

    public GeographyChangeRequestCreatedNotificationHandler(INotificationsDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    public async Task Handle(GeographyChangeRequestCreatedEvent notification, CancellationToken ct)
    {
        List<Guid> adminIds = await _mediator.Send(
            new GetUserIdsByRoleQuery("Admin"), ct);

        DateTime now = DateTime.UtcNow;

        foreach (Guid adminId in adminIds)
        {
            _db.NotificationLogs.Add(new NotificationLog
            {
                Id = Guid.NewGuid(),
                UserId = adminId,
                Type = "GeographyChangeRequestCreated",
                Payload = JsonSerializer.Serialize(notification),
                Channel = "Log",
                Status = NotificationStatus.Pending,
                CreatedAt = now,
                UpdatedAt = now
            });
        }

        if (adminIds.Count > 0)
            await _db.SaveChangesAsync(ct);
    }
}
