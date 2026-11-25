using Guidhub.Modules.Accounts.Application.Authentication.Command.AuthenticateWithTelegram;
using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Authentication.Command.TelegramBotLogin;

public sealed class TelegramBotLoginHandler
    : IRequestHandler<TelegramBotLoginCommand, AuthenticateWithTelegramResult>
{
    private readonly IAccountsDbContext _db;
    private readonly ITokenService _tokens;

    public TelegramBotLoginHandler(IAccountsDbContext db, ITokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    public async Task<AuthenticateWithTelegramResult> Handle(
        TelegramBotLoginCommand request, CancellationToken ct)
    {
        User? user = await _db.Users.FirstOrDefaultAsync(u => u.TelegramId == request.TelegramId, ct);
        bool isNew = false;

        if (user is null)
        {
            string username = string.IsNullOrWhiteSpace(request.Username)
                ? $"user_{request.TelegramId}"
                : request.Username.Trim().ToLowerInvariant();

            // Коллизия: если username занят другим telegramId — добавляем суффикс
            string baseUsername = username;
            int suffix = 2;
            while (await _db.Users.AnyAsync(u => u.Username == username, ct))
            {
                username = $"{baseUsername}_{suffix++}";
            }

            user = User.Create(
                telegramId: request.TelegramId,
                telegramUsername: request.TelegramUsername,
                username: username,
                firstName: request.FirstName ?? "User",
                fullName: $"{request.FirstName} {request.LastName}".Trim(),
                phone: string.Empty);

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
