using MediatR;

namespace Guidhub.Modules.Geography.Application.Commands.CreateCity;

public sealed record CreateCityCommand(Guid RegionId, string Name) : IRequest<Guid>;
