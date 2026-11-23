using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetEventPaymentInfo;

public sealed class GetEventPaymentInfoHandler : IRequestHandler<GetEventPaymentInfoQuery, EventPaymentInfoDto>
{
    private readonly IToursDbContext _db;

    public GetEventPaymentInfoHandler(IToursDbContext db)
    {
        _db = db;
    }

    public async Task<EventPaymentInfoDto> Handle(GetEventPaymentInfoQuery request, CancellationToken ct)
    {
        Event? @event = await _db.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.EventId && e.DeletedAt == null, ct);

        if (@event == null)
            throw new InvalidOperationException("Event not found.");

        return new EventPaymentInfoDto(@event.PaymentType, @event.PrepaymentAmount);
    }
}
