using MediatR;

namespace Guidhub.Modules.Bookings.Application.Bookings.Queries.GetBookingParticipants;

public sealed record BookingParticipantsDto(Guid GuideId, Guid ClientUserId);

public sealed record GetBookingParticipantsQuery(Guid BookingId) : IRequest<BookingParticipantsDto>;
