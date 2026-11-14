namespace Guidhub.Modules.Bookings.Application.Bookings.Queries.GetGuideBookings;

public sealed record GuideBookingDto(
    Guid Id,
    Guid EventId,
    Guid SlotId,
    string ClientPhone,
    int AdultsCount,
    int ChildrenCount,
    string Status,
    DateTime CreatedAt
);
