using MediatR;
using Guidhub.Modules.Geography.Application.Queries.GetChangeRequests; // Берем DTO оттуда

namespace Guidhub.Modules.Geography.Application.Queries.GetMyChangeRequests;

public sealed record GetMyChangeRequestsQuery(Guid UserId) : IRequest<List<ChangeRequestDto>>;
