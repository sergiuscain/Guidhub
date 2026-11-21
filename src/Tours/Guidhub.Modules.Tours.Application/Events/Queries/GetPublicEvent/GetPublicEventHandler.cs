using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetPublicEvent;

public sealed class GetPublicEventHandler : IRequestHandler<GetPublicEventQuery, PublicEventDto>
{
    private readonly IToursDbContext _db;
    public GetPublicEventHandler(IToursDbContext db)
    {
        _db = db;
    }

    public async Task<PublicEventDto> Handle(GetPublicEventQuery request, CancellationToken ct)
    {
        Event? @event = await _db.Events
            .AsNoTracking()
            .Include(e => e.Photos)
            .FirstOrDefaultAsync(e => e.Id == request.EventId && e.DeletedAt == null, ct);

        if (@event == null)
            throw new KeyNotFoundException("Event not found.");

        // Публично показываем только Published и Archived
        if (@event.Status != Domain.Events.EventStatus.Published && @event.Status != Domain.Events.EventStatus.Archived)
            throw new KeyNotFoundException("Event not found.");

        return new PublicEventDto(
            @event.Id,
            @event.GuideId,
            @event.Title,
            @event.Description,
            @event.Price,
            @event.Currency,
            @event.DeparturePoint,
            @event.DurationExcursion,
            @event.CoverPhotoUrl,
            @event.Status.ToString(),
            @event.PaymentType,
            @event.Photos.OrderBy(p => p.SortOrder).Select(p => p.Url).ToList()
        );
    }
}
