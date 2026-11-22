using MediatR;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.ConfirmPayment;

public sealed record ConfirmPaymentCommand(Guid PaymentId, Guid GuideId) : IRequest<Unit>;
