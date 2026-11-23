using Guidhub.Modules.Payments.Domain.Payments;
using MediatR;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.MarkPaymentAsRefunded;

public sealed record MarkPaymentAsRefundedCommand(
    Guid PaymentId,
    Guid UserId,
    RefundedMarkedBy MarkedBy
) : IRequest<Unit>;
