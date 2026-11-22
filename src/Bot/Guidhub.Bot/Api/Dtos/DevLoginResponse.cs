using System.Text.Json.Serialization;

namespace Guidhub.Bot.Api.Dtos;

public sealed record DevLoginResponse(
    [property: JsonPropertyName("userId")] Guid UserId,
    [property: JsonPropertyName("username")] string Username,
    [property: JsonPropertyName("isNewUser")] bool IsNewUser);
