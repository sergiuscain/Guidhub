using Guidhub.Modules.Tours.Domain.Events;
using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetEventPaymentInfo;

public sealed record EventPaymentInfoDto(PaymentType Type, decimal? PrepaymentAmount);

public sealed record GetEventPaymentInfoQuery(Guid EventId) : IRequest<EventPaymentInfoDto>;
