using MediatR;

namespace Guidhub.Modules.Bookings.Application.Bookings.Queries.GetGuideBookings;

public sealed record GetGuideBookingsQuery(Guid GuideId) : IRequest<List<GuideBookingDto>>;
