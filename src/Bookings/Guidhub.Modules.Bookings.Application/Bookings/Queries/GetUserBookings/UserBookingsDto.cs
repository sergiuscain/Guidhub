

namespace Guidhub.Modules.Bookings.Application.Bookings.Queries.GetUserBookings;

public sealed record UserBookingsDto(
    Guid Id,
    Guid EventId, // TODO: в будущем надо вместо Id присылать название
    Guid SlotId, // TODO: а здесь время начала слота
    int AdultsCount,
    int ChildrenCount,
    string Status,
    DateTime CreatedAt
);
