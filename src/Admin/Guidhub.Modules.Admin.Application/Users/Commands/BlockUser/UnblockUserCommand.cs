using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Commands.BlockUser;

public sealed record UnblockUserCommand(Guid TargetUserId) : IRequest<Unit>;
