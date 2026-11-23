using Guidhub.Modules.Accounts.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetUserStatus;

public sealed class GetUserStatusHandler : IRequestHandler<GetUserStatusQuery, UserStatusDto>
{
    private readonly IAccountsDbContext _db;

    public GetUserStatusHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<UserStatusDto> Handle(GetUserStatusQuery request, CancellationToken ct)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == request.UserId)
            .Select(u => new { u.Status, u.BlockReason })
            .FirstOrDefaultAsync(ct);

        if (user == null)
            throw new InvalidOperationException("User not found.");

        return new UserStatusDto(user.Status.ToString(), user.BlockReason);
    }
}
