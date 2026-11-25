using Guidhub.Modules.Accounts.Application.Authentication.Command.AuthenticateWithTelegram;
using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Authentication.Command.DevLogin;

public sealed class DevLoginHandler : IRequestHandler<DevLoginCommand, AuthenticateWithTelegramResult>
{
    private readonly IAccountsDbContext _db;
    private readonly ITokenService _tokens;

    public DevLoginHandler(IAccountsDbContext db, ITokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    public async Task<AuthenticateWithTelegramResult> Handle(DevLoginCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
            throw new ArgumentException("Username is required.");

        string username = request.Username.Trim().ToLowerInvariant();

        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username, ct);
        bool isNew = false;

        if (user == null)
        {
            // Генерируем фейковый TelegramId, чтобы не конфликтовать с реальными
            long fakeTgId = -Random.Shared.NextInt64(100000, 999999);

            user = User.Create(
                telegramId: fakeTgId,
                telegramUsername: null,
                username: username,
                firstName: "Dev",
                fullName: "Dev User",
                phone: "+70000000000");

            _db.Users.Add(user);
            _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = 1, AssignedAt = DateTime.UtcNow });
            await _db.SaveChangesAsync(ct);
            isNew = true;
        }

        List<string> roles = await _db.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
            .ToListAsync(ct);

        string token = _tokens.CreateToken(user, roles);
        return new AuthenticateWithTelegramResult(token, user.Id, user.Username, isNew);
    }
}
