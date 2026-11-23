namespace Guidhub.Modules.Accounts.Application.Authentication.Command.TelegramBotLogin;

public sealed record TelegramBotAuthRequest(
    long TelegramId,
    string TelegramUsername,
    string? Username,
    string? FirstName,
    string? LastName,
    string? PhotoUrl);
