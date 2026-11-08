using MediatR;

namespace Guidhub.Modules.Accounts.Application.Authentication.Command.AuthenticateWithTelegram;

public sealed record AuthenticateWithTelegramCommand(TelegramAuthData Data)
    : IRequest<AuthenticateWithTelegramResult>;

public sealed record AuthenticateWithTelegramResult(string Token, Guid UserId, string Username, bool IsNewUser);
