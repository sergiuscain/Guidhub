using MediatR;

namespace Guidhub.Modules.Geography.Application.Commands.CreateRegion;

public sealed record CreateRegionCommand(Guid CountryId, string Name) : IRequest<Guid>;
