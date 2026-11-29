using Guidhub.Modules.Accounts.Application.Guides.Queries.CheckUserIsGuide;
using Guidhub.Modules.Geography.Application.Queries.ValidateGeography;
using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Application.Events.Commands.CreateEvent;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;

public sealed class CreateEventHandler : IRequestHandler<CreateEventCommand, Guid>
{
    private readonly IToursDbContext _db;
    private readonly IMediator _mediator;

    public CreateEventHandler(IToursDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    public async Task<Guid> Handle(CreateEventCommand request, CancellationToken ct)
    {
        // 1. Пользователь — активный гид?
        await _mediator.Send(new CheckUserIsGuideQuery(request.GuideId), ct);

        // 2. География валидна (существование + активность + иерархия)?
        await _mediator.Send(new ValidateGeographyQuery(
            request.CountryId,
            request.RegionId,
            request.CityId,
            request.LocationId), ct);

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
