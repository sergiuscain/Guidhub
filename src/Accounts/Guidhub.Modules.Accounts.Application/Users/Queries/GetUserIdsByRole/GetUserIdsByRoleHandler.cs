using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Shared.Contracts.Accounts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetUserIdsByRole;

public sealed class GetUserIdsByRoleHandler : IRequestHandler<GetUserIdsByRoleQuery, List<Guid>>
{
    private readonly IAccountsDbContext _db;

    public GetUserIdsByRoleHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<List<Guid>> Handle(GetUserIdsByRoleQuery request, CancellationToken ct)
    {
        return await _db.UserRoles
            .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.Name })
            .Where(x => x.Name == request.RoleName)
            .Select(x => x.UserId)
            .Distinct()
            .ToListAsync(ct);
    }
}
