namespace Guidhub.Modules.Bookings.Domain.Bookings;

public enum BookingStatus
{
    Requested,
    Approved,
    Rejected,
    Cancelled
}

public enum CancelledBy
{
    Client,
    Guide,
    SlotCancelled,
    Admin
}
