using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetUserRoles;

public sealed record GetUserRolesQuery(Guid UserId) : IRequest<List<string>>;
