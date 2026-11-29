using Guidhub.Modules.Tours.Domain.Events;
using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Commands.CreateEvent;

public sealed record CreateEventCommand(
    Guid GuideId,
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
) : IRequest<Guid>;
