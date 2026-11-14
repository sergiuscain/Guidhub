using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Events.Commands.PublishEvent;

public sealed class PublishEventHandler : IRequestHandler<PublishEventCommand, Unit>
{
    private readonly IToursDbContext _db;

    public PublishEventHandler(IToursDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(PublishEventCommand request, CancellationToken ct)
    {
        // Ищем событие и проверяем, что оно принадлежит этому гиду
        Event? @event = await _db.Events.FirstOrDefaultAsync(
            e => e.Id == request.EventId && e.GuideId == request.GuideId && e.DeletedAt == null, ct);

        if (@event == null)
            throw new UnauthorizedAccessException("Event not found or you don't have permission.");

        if (@event.Status != EventStatus.Draft)
            throw new InvalidOperationException("Only Draft events can be published.");

        @event.Status = EventStatus.Published;
        @event.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
