using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Commands.TogglePrivacy;

public sealed record TogglePrivacyCommand(Guid UserId, bool IsPublic) : IRequest<Unit>;
