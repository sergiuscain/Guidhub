using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Children;

public sealed record GetMyChildrenQuery(Guid UserId) : IRequest<List<UserChildDto>>;
