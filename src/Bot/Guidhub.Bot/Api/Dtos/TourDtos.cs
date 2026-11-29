using System.Text.Json.Serialization;

namespace Guidhub.Bot.Api.Dtos;

// Элемент списка мероприятий гида (GET /tours/guides/{guideId}/events).
// Лёгкий — только то, что нужно для списка.
public sealed record GuideEventListItemDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("coverPhotoUrl")] string? CoverPhotoUrl,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("status")] string Status);

// Полная карточка мероприятия (GET /tours/events/my/{id}).
public sealed record EventDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("guideId")] Guid GuideId,
    [property: JsonPropertyName("countryId")] Guid CountryId,
    [property: JsonPropertyName("regionId")] Guid RegionId,
    [property: JsonPropertyName("cityId")] Guid CityId,
    [property: JsonPropertyName("locationId")] Guid LocationId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("departurePoint")] string DeparturePoint,
    [property: JsonPropertyName("durationExcursion")] string? DurationExcursion,
    [property: JsonPropertyName("coverPhotoUrl")] string? CoverPhotoUrl,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("paymentType")] string PaymentType,
    [property: JsonPropertyName("prepaymentAmount")] decimal? PrepaymentAmount);

// Тело POST /tours/events. currency НЕ передаём — бэк ставит RUB.
// prepaymentAmount — только для paymentType=Prepayment, в рублях.
public sealed record CreateEventRequest(
    [property: JsonPropertyName("countryId")] Guid CountryId,
    [property: JsonPropertyName("regionId")] Guid RegionId,
    [property: JsonPropertyName("cityId")] Guid CityId,
    [property: JsonPropertyName("locationId")] Guid LocationId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("departurePoint")] string DeparturePoint,
    [property: JsonPropertyName("durationExcursion")] string? DurationExcursion,
    [property: JsonPropertyName("coverPhotoUrl")] string? CoverPhotoUrl,
    [property: JsonPropertyName("paymentType")] string PaymentType,
    [property: JsonPropertyName("prepaymentAmount")] decimal? PrepaymentAmount);

// Ответ POST /tours/events — только id.
public sealed record CreateEventResponse(
    [property: JsonPropertyName("eventId")] Guid EventId);
