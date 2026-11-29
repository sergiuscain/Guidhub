namespace Guidhub.Modules.Bookings.Application.Bookings.Queries.GetUserBookings;

public sealed record UserBookingsDto(
    Guid Id,
    Guid EventId,
    string EventTitle,
    Guid SlotId,
    DateTime SlotStartTime,
    int AdultsCount,
    int ChildrenCount,
    string Status,
    DateTime CreatedAt
);
