using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetEventPrice;

public sealed class GetEventPriceHandler : IRequestHandler<GetEventPriceQuery, decimal>
{
    private readonly IToursDbContext _db;

    public GetEventPriceHandler(IToursDbContext db)
    {
        _db = db;
    }

    public async Task<decimal> Handle(GetEventPriceQuery request, CancellationToken ct)
    {
        Event? @event = await _db.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.EventId && e.DeletedAt == null, ct);

        if (@event == null)
            throw new InvalidOperationException("Event not found.");

        return @event.Price;
    }
}
