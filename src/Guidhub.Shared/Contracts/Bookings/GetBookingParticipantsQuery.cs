using MediatR;

namespace Guidhub.Shared.Contracts.Bookings;

public sealed record BookingParticipantsDto(Guid GuideId, Guid ClientUserId);

public sealed record GetBookingParticipantsQuery(Guid BookingId) : IRequest<BookingParticipantsDto>;
