using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Events.Commands.DeleteEvent;

public sealed class DeleteEventHandler : IRequestHandler<DeleteEventCommand, Unit>
{
    private readonly IToursDbContext _db;

    public DeleteEventHandler(IToursDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(DeleteEventCommand request, CancellationToken ct)
    {
        Event? @event = await _db.Events.FirstOrDefaultAsync(
            e => e.Id == request.EventId && e.GuideId == request.GuideId, ct);

        if (@event == null)
            throw new UnauthorizedAccessException("Event not found or you don't have permission.");

        @event.DeletedAt = DateTime.UtcNow;
        @event.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
