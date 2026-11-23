using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetMyProfile;

public sealed class GetMyProfileHandler : IRequestHandler<GetMyProfileQuery, UserProfileDto>
{
    private readonly IAccountsDbContext _db;

    public GetMyProfileHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<UserProfileDto> Handle(GetMyProfileQuery request, CancellationToken ct)
    {
        User? user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UserId, ct);

        if (user == null)
            throw new UnauthorizedAccessException("User not found.");
        // Подтягиваем роли
        List<string> roles = await _db.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
            .ToListAsync(ct);

        return new UserProfileDto(
            user.Id,
            user.Username,
            user.FirstName,
            user.LastName,
            user.MiddleName,
            user.FullName,
            user.Phone,
            user.Email,
            user.PhotoUrl,
            user.DateOfBirth,
            user.BloodType,
            user.IsProfilePublic,
            roles
        );
    }
}
