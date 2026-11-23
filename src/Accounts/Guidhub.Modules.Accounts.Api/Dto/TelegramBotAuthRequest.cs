namespace Guidhub.Modules.Accounts.Api.Dto;

public sealed record TelegramBotAuthRequest(
    long TelegramId,
    string TelegramUsername,
    string? Username,
    string? FirstName,
    string? LastName,
    string? PhotoUrl);
