using Guidhub.Modules.Accounts.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.CheckUserRole;
// TODO: перенести этот метод в Account модуль, а в этом модуле запрашивать роль через MediatR
public sealed class CheckUserRoleHandler : IRequestHandler<CheckUserRoleQuery, bool>
{
    private readonly IAccountsDbContext _db;

    public CheckUserRoleHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<bool> Handle(CheckUserRoleQuery request, CancellationToken ct)
    {
        return await _db.UserRoles
            .Where(ur => ur.UserId == request.UserId)
            .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
            .AnyAsync(roleName => roleName == request.RoleName, ct);
    }
}
