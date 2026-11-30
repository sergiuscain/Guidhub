using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Shared.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Events.Queries.ValidateEventOwnership;

public sealed class ValidateEventOwnershipHandler : IRequestHandler<ValidateEventOwnershipQuery, Unit>
{
    private readonly IToursDbContext _db;

    public ValidateEventOwnershipHandler(IToursDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(ValidateEventOwnershipQuery request, CancellationToken ct)
    {
        // 1. Событие существует и не удалено
        var eventInfo = await _db.Events
            .Where(e => e.Id == request.EventId && e.DeletedAt == null)
            .Select(e => new { e.GuideId })
            .FirstOrDefaultAsync(ct);

        if (eventInfo is null)
            throw new KeyNotFoundException("Event not found.");

        // 2. Событие принадлежит этому гиду
        if (eventInfo.GuideId != request.GuideId)
            throw new ForbiddenException("You do not own this event.");

        return Unit.Value;
    }
}
