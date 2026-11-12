using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Commands.DeleteMyProfile;

public sealed record DeleteMyProfileCommand(Guid UserId) : IRequest<Unit>;
