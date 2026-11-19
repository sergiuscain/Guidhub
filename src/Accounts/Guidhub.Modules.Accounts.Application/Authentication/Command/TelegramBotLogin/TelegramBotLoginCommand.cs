using Guidhub.Modules.Accounts.Application.Authentication.Command.AuthenticateWithTelegram;
using MediatR;

namespace Guidhub.Modules.Accounts.Application.Authentication.Command.TelegramBotLogin;

public sealed record TelegramBotLoginCommand(
    long TelegramId,
    string? TelegramUsername,
    string? Username,
    string? FirstName,
    string? LastName,
    string? PhotoUrl)
    : IRequest<AuthenticateWithTelegramResult>;
