using MediatR;

namespace Guidhub.Modules.Geography.Application.Queries.Locations;

public sealed record LocationDto(Guid Id, string Name);

public sealed record GetLocationsByCityQuery(int CityId) : IRequest<List<LocationDto>>;
