using System.Text.Json.Serialization;

namespace Guidhub.Bot.Api.Dtos;

public sealed record TelegramBotAuthRequest(
    [property: JsonPropertyName("telegramId")] long TelegramId,
    [property: JsonPropertyName("username")] string? Username,
    [property: JsonPropertyName("firstName")] string? FirstName,
    [property: JsonPropertyName("lastName")] string? LastName);
