using System.Text.Json.Serialization;

namespace Guidhub.Bot.Api.Dtos;

public sealed record TogglePrivacyRequest(
    [property: JsonPropertyName("isPublic")] bool IsPublic);
