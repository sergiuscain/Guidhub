using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Guides;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Users.Queries.GetPublicProfile;

public sealed class GetPublicProfileHandler : IRequestHandler<GetPublicProfileQuery, PublicProfileDto>
{
    private readonly IAccountsDbContext _db;

    public GetPublicProfileHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<PublicProfileDto> Handle(GetPublicProfileQuery request, CancellationToken ct)
    {
        // Ищем пользователя по username
        User? user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == request.Username, ct);

        // Если пользователя нет, или он удален, или профиль скрыт — кидаем 404
        if (user == null || user.Status != Domain.Users.UserStatus.Active || !user.IsProfilePublic)
            throw new KeyNotFoundException("Profile not found or is private.");

        // Проверяем, является ли он гидом (есть ли запись в таблице Guides)
        Guide? guide = await _db.Guides
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.UserId == user.Id, ct);

        return new PublicProfileDto(
            user.Username,
            user.FirstName,
            user.LastName,
            user.FullName,
            user.PhotoUrl,
            guide?.Bio,
            IsGuide: guide != null
        );
    }
}
