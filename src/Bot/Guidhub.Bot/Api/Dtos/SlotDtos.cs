using System.Text.Json.Serialization;

namespace Guidhub.Bot.Api.Dtos;

/// <summary>
/// Слот мероприятия.
/// Public (GET /slots/events/{eventId}) — только Active, без status/bookedCount.
/// My (GET /slots/events/my/{eventId}) — все, со status и bookedCount.
/// Бот использует My-версию для гида, public — для клиента (шаг 8).
/// </summary>
public sealed record SlotDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("startsAt")] DateTime StartsAt,
    [property: JsonPropertyName("capacity")] int Capacity,
    [property: JsonPropertyName("availableSeats")] int AvailableSeats,
    [property: JsonPropertyName("bookedCount")] int? BookedCount,
    [property: JsonPropertyName("status")] string? Status);

public sealed record CreateSlotRequest(
    [property: JsonPropertyName("startsAt")] DateTime StartsAt,
    [property: JsonPropertyName("capacity")] int Capacity);

public sealed record CreateSlotResponse(
    [property: JsonPropertyName("slotId")] Guid SlotId);
