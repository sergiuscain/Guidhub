using Guidhub.Modules.Tours.Domain.Events;

namespace Guidhub.Modules.Tours.Application.Events.Commands.CreateEvent;

public sealed record CreateEventRequest(
    Guid CountryId,
    Guid RegionId,
    Guid CityId,
    Guid LocationId,
    string Title,
    string Description,
    decimal Price,
    string DeparturePoint,
    string DurationExcursion,
    string? CoverPhotoUrl,
    PaymentType PaymentType,
    decimal? PrepaymentAmount
);
