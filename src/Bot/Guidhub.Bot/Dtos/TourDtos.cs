using System.Text.Json.Serialization;

namespace Guidhub.Bot.Api.Dtos;

public sealed record GuideEventListItemDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("coverPhotoUrl")] string? CoverPhotoUrl,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("status")] string Status);

public sealed record EventDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("guideId")] Guid GuideId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("departurePoint")] string DeparturePoint,
    [property: JsonPropertyName("durationMinutes")] int? DurationMinutes,
    [property: JsonPropertyName("coverPhotoUrl")] string? CoverPhotoUrl,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("paymentType")] string PaymentType);
