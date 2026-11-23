using Guidhub.Modules.Geography.Application.Queries.GetChangeRequests; // Берем DTO оттуда
using MediatR;

namespace Guidhub.Modules.Geography.Application.Queries.GetMyChangeRequests;

public sealed record GetMyChangeRequestsQuery(Guid UserId) : IRequest<List<ChangeRequestDto>>;
