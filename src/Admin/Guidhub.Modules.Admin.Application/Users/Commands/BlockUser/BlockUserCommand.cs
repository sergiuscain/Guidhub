using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Commands.BlockUser;

public sealed record BlockUserCommand(
    Guid TargetUserId,
    Guid AdminId,
    string Reason
) : IRequest<Unit>;
