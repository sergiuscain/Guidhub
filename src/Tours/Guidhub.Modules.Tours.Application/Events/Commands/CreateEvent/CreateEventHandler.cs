using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Commands.CreateEvent;

public sealed class CreateEventHandler : IRequestHandler<CreateEventCommand, Guid>
{
    private readonly IToursDbContext _db;

    public CreateEventHandler(IToursDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(CreateEventCommand request, CancellationToken ct)
    {
        Event @event = new Event
        {
            Id = Guid.NewGuid(),
            GuideId = request.GuideId,
            CountryId = request.CountryId,
            RegionId = request.RegionId,
            CityId = request.CityId,
            LocationId = request.LocationId,
            Title = request.Title,
            Description = request.Description,
            Price = request.Price,
            Currency = "RUB", // Пока только RUB
            DeparturePoint = request.DeparturePoint,
            DurationExcursion = request.DurationExcursion,
            CoverPhotoUrl = request.CoverPhotoUrl,
            Status = EventStatus.Draft, // Всегда Draft при создании
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            PaymentType = request.PaymentType,
            PrepaymentAmount = request.PrepaymentAmount
        };

        _db.Events.Add(@event);
        await _db.SaveChangesAsync(ct);
        return @event.Id;
    }
}
