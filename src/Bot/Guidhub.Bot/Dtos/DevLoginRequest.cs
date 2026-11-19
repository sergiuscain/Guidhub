using System.Text.Json.Serialization;

namespace Guidhub.Bot.Dtos;

public sealed record DevLoginRequest(
    [property: JsonPropertyName("username")] string Username);
