using MediatR;

namespace Guidhub.Modules.Geography.Application.Commands.ReviewChangeRequest;

public sealed record ReviewChangeRequestCommand(
    Guid RequestId,
    Guid AdminId,
    bool IsApproved,
    string? ModeratorComment
) : IRequest<Unit>;
