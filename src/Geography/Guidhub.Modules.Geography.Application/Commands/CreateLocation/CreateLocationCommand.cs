using MediatR;

namespace Guidhub.Modules.Geography.Application.Commands.CreateLocation;

public sealed record CreateLocationCommand(
    Guid UserId,
    int CityId,
    string Name,
    string? Description
) : IRequest<Guid>;
