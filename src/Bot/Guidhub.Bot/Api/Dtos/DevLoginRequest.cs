using System.Text.Json.Serialization;

namespace Guidhub.Bot.Api.Dtos;

public sealed record DevLoginRequest(
    [property: JsonPropertyName("username")] string Username);
