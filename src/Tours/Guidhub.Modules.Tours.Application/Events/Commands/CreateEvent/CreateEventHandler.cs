using Guidhub.Modules.Accounts.Application.Guides.Queries.CheckUserIsGuide;
using Guidhub.Modules.Geography.Application.Queries.ValidateGeography;
using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Commands.CreateEvent;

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

        // 3. Валидация полей
        string title = request.Title?.Trim() ?? string.Empty;
        if (title.Length < 5 || title.Length > 128)
            throw new ArgumentException("Title must be between 5 and 128 characters.");

        string description = request.Description?.Trim() ?? string.Empty;
        if (description.Length < 10 || description.Length > 2000)
            throw new ArgumentException("Description must be between 10 and 2000 characters.");

        string departurePoint = request.DeparturePoint?.Trim() ?? string.Empty;
        if (departurePoint.Length < 2 || departurePoint.Length > 256)
            throw new ArgumentException("DeparturePoint must be between 2 and 256 characters.");

        string durationExcursion = request.DurationExcursion?.Trim() ?? string.Empty;
        if (durationExcursion.Length < 2 || durationExcursion.Length > 64)
            throw new ArgumentException("DurationExcursion must be between 2 and 64 characters.");

        if (request.Price <= 0 || request.Price > 1_000_000)
            throw new ArgumentException("Price must be greater than 0 and not exceed 1,000,000.");

        string? coverPhotoUrl = request.CoverPhotoUrl?.Trim();
        if (!string.IsNullOrEmpty(coverPhotoUrl))
        {
            if (coverPhotoUrl.Length > 512)
                throw new ArgumentException("CoverPhotoUrl must not exceed 512 characters.");

            if (!Uri.TryCreate(coverPhotoUrl, UriKind.Absolute, out Uri? uri))
                throw new ArgumentException("CoverPhotoUrl must be a valid absolute URL.");

            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                throw new ArgumentException("CoverPhotoUrl must be an http/https URL.");
        }
        else
        {
            coverPhotoUrl = null;
        }

        if (request.PaymentType == PaymentType.Prepayment)
        {
            if (request.PrepaymentAmount is not decimal prepayment || prepayment <= 0)
                throw new ArgumentException("PrepaymentAmount is required and must be greater than 0 when PaymentType is Prepayment.");

            if (prepayment > request.Price)
                throw new ArgumentException("PrepaymentAmount must not exceed Price.");
        }
        else
        {
            if (request.PrepaymentAmount is not null)
                throw new ArgumentException("PrepaymentAmount must be null unless PaymentType is Prepayment.");
        }

        // 4. Создание
        Event @event = new Event
        {
            Id = Guid.NewGuid(),
            GuideId = request.GuideId,
            CountryId = request.CountryId,
            RegionId = request.RegionId,
            CityId = request.CityId,
            LocationId = request.LocationId,
            Title = title,
            Description = description,
            Price = request.Price,
            Currency = "RUB",
            DeparturePoint = departurePoint,
            DurationExcursion = durationExcursion,
            CoverPhotoUrl = coverPhotoUrl,
            Status = EventStatus.Draft,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            PaymentType = request.PaymentType,
            PrepaymentAmount = request.PaymentType == PaymentType.Prepayment ? request.PrepaymentAmount : null
        };

        _db.Events.Add(@event);
        await _db.SaveChangesAsync(ct);
        return @event.Id;
    }
}
