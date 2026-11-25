using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Authentication.Command.AuthenticateWithTelegram;

public sealed class AuthenticateWithTelegramHandler
    : IRequestHandler<AuthenticateWithTelegramCommand, AuthenticateWithTelegramResult>
{
    private readonly IAccountsDbContext _db;
    private readonly ITelegramAuthService _telegram;
    private readonly ITokenService _tokens;

    public AuthenticateWithTelegramHandler(
        IAccountsDbContext db,
        ITelegramAuthService telegram,
        ITokenService tokens)
    {
        _db = db;
        _telegram = telegram;
        _tokens = tokens;
    }

    public async Task<AuthenticateWithTelegramResult> Handle(
        AuthenticateWithTelegramCommand request,
        CancellationToken ct)
    {
        if (!_telegram.Validate(request.Data))
            throw new UnauthorizedAccessException("Invalid Telegram auth data.");

        User? user = await _db.Users.FirstOrDefaultAsync(u => u.TelegramId == request.Data.Id, ct);
        bool isNew = false;

        if (user is null)
        {
            string username = string.IsNullOrWhiteSpace(request.Data.Username)
                ? $"tg_{request.Data.Id}"
                : request.Data.Username.Trim().ToLowerInvariant();

            // Коллизия: если username занят другим telegramId — добавляем суффикс
            string baseUsername = username;
            int suffix = 2;
            while (await _db.Users.AnyAsync(u => u.Username == username, ct))
            {
                username = $"{baseUsername}_{suffix++}";
            }

            user = User.Create(
                telegramId: request.Data.Id,
                telegramUsername: null,
                username: username,
                firstName: request.Data.FirstName ?? "User",
                fullName: $"{request.Data.FirstName} {request.Data.LastName}".Trim(),
                phone: string.Empty); // телефон дозаполнит пользователь в профиле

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
