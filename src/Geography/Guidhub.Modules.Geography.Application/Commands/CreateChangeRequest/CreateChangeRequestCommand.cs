using MediatR;

namespace Guidhub.Modules.Geography.Application.Commands.CreateChangeRequest;

public sealed record CreateChangeRequestCommand(
    Guid UserId,
    string RequestedText,
    string? Comment
) : IRequest<Guid>;
