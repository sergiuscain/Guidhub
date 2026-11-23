

using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetMyEvent;

public sealed class GetMyEventHandler : IRequestHandler<GetMyEventQuery, Event>
{
    private readonly IToursDbContext _db;
    public GetMyEventHandler(IToursDbContext db)
    {
        _db = db;
    }
    public async Task<Event> Handle(GetMyEventQuery request, CancellationToken cancellationToken)
    {
        return await _db.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken); //TODO: добавить проверку на GuideId == User.Id. И переписать везде, под эту правку
    }
}
