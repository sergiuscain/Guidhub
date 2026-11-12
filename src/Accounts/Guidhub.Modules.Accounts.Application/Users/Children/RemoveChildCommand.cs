using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Children;

public sealed record RemoveChildCommand(Guid UserId, Guid ChildId) : IRequest<Unit>;
