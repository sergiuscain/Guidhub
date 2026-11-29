using Guidhub.Modules.Tours.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetEventTitle;

public sealed class GetEventTitleHandler : IRequestHandler<GetEventTitleQuery, string>
{
    private readonly IToursDbContext _db;

    public GetEventTitleHandler(IToursDbContext db)
    {
        _db = db;
    }

    public async Task<string> Handle(GetEventTitleQuery request, CancellationToken ct)
    {
        string? title = await _db.Events
            .Where(e => e.Id == request.EventId)
            .Select(e => e.Title)
            .FirstOrDefaultAsync(ct);

        if (title is null)
            throw new KeyNotFoundException("Event not found.");

        return title;
    }
}
