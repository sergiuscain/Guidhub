using MediatR;

namespace Guidhub.Modules.Bookings.Application.Bookings.Queries.GetUserBookings;

public sealed record GetUserBookingsQuery(Guid userId) : IRequest<List<UserBookingsDto>>;
