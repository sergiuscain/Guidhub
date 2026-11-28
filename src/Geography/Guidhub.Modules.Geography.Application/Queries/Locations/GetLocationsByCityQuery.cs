using MediatR;

namespace Guidhub.Modules.Geography.Application.Queries.Locations;

public sealed record LocationDto(Guid Id, Guid CityId, string Name, string? Description);

public sealed record GetLocationsByCityQuery(Guid CityId) : IRequest<List<LocationDto>>;
