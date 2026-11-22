using Guidhub.Modules.Accounts.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetUserRoles;

public sealed class GetUserRolesHandler : IRequestHandler<GetUserRolesQuery, List<string>>
{
    private readonly IAccountsDbContext _db;

    public GetUserRolesHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<List<string>> Handle(GetUserRolesQuery request, CancellationToken ct)
    {
        return await _db.UserRoles
            .Where(ur => ur.UserId == request.UserId)
            .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
            .ToListAsync(ct);
    }
}
