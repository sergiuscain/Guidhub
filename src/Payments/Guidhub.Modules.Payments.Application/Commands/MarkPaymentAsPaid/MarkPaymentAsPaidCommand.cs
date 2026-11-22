using MediatR;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.MarkPaymentAsPaid;

public sealed record MarkPaymentAsPaidCommand(Guid PaymentId, Guid ClientUserId) : IRequest<Unit>;
