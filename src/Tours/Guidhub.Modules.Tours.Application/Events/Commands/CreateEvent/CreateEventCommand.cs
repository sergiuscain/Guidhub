using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Commands.CreateEvent;

public sealed record CreateEventCommand(
    Guid GuideId,
    int CountryId,
    int RegionId,
    int CityId,
    Guid LocationId,
    string Title,
    string Description,
    decimal Price,
    string DeparturePoint,
    int? DurationMinutes,
    string? CoverPhotoUrl
) : IRequest<Guid>;
