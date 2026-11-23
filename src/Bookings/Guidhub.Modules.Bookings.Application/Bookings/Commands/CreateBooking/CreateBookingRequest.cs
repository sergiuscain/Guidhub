namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.CreateBooking;

public sealed record CreateBookingRequest(
    Guid SlotId,
    Guid EventId,
    Guid GuideId,
    int AdultsCount,
    int ChildrenCount,
    string Phone,
    string? Comment,
    List<ChildDto> Children
);
