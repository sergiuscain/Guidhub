using MediatR;

namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.RejectBooking;

public sealed record RejectBookingCommand(
    Guid BookingId,
    Guid GuideId,
    string Reason
) : IRequest<Unit>;
