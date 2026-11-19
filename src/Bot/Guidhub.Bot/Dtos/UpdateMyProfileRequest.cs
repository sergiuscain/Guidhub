using System.Text.Json.Serialization;

namespace Guidhub.Bot.Api.Dtos;

public sealed record UpdateMyProfileRequest(
    [property: JsonPropertyName("userId")] Guid UserId,
    [property: JsonPropertyName("firstName")] string FirstName,
    [property: JsonPropertyName("lastName")] string? LastName,
    [property: JsonPropertyName("middleName")] string? MiddleName,
    [property: JsonPropertyName("phone")] string Phone,
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("dateOfBirth")] DateOnly? DateOfBirth,
    [property: JsonPropertyName("bloodType")] string? BloodType,
    [property: JsonPropertyName("isProfilePublic")] bool IsProfilePublic);
