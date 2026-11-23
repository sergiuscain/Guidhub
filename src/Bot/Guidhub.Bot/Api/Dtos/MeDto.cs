using System.Text.Json.Serialization;

namespace Guidhub.Bot.Api.Dtos;

public sealed record MeDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("username")] string Username,
    [property: JsonPropertyName("firstName")] string FirstName,
    [property: JsonPropertyName("lastName")] string? LastName,
    [property: JsonPropertyName("middleName")] string? MiddleName,
    [property: JsonPropertyName("fullName")] string FullName,
    [property: JsonPropertyName("phone")] string Phone,
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("photoUrl")] string? PhotoUrl,
    [property: JsonPropertyName("dateOfBirth")] DateOnly? DateOfBirth,
    [property: JsonPropertyName("bloodType")] string? BloodType,
    [property: JsonPropertyName("isProfilePublic")] bool IsProfilePublic,
    [property: JsonPropertyName("roles")] IReadOnlyList<string> Roles);

public static class MeDtoExtensions
{
    public static bool IsGuide(this MeDto me)
    {
        return me.Roles.Any(r => string.Equals(r, "Guide", StringComparison.OrdinalIgnoreCase));
    }
}
