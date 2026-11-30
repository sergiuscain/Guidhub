using MediatR;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetUserIdsByRole;

public sealed record GetUserIdsByRoleQuery(string RoleName) : IRequest<List<Guid>>;
