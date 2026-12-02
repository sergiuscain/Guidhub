using MediatR;

namespace Guidhub.Shared.Contracts.Payments;

public sealed record CancelPaymentByBookingCommand(Guid BookingId) : IRequest<Unit>;
