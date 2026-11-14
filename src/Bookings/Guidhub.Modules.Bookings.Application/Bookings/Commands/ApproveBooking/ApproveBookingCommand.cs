using MediatR;

namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.ApproveBooking;

public sealed record ApproveBookingCommand(Guid BookingId, Guid GuideId) : IRequest<Unit>;
