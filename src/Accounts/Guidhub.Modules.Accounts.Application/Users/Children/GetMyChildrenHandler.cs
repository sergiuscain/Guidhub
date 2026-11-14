using Guidhub.Modules.Accounts.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Children;

public sealed class GetMyChildrenHandler : IRequestHandler<GetMyChildrenQuery, List<UserChildDto>>
{
    private readonly IAccountsDbContext _db;
    public GetMyChildrenHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<List<UserChildDto>> Handle(GetMyChildrenQuery request, CancellationToken ct)
    {
        return await _db.UserChildren
            .Where(c => c.UserId == request.UserId)
            .Select(c => new UserChildDto(c.Id, c.FullName, c.DateOfBirth))
            .ToListAsync(ct);
    }
}
