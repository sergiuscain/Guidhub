using MediatR;
namespace Guidhub.Modules.Geography.Application.Queries.GetChangeRequests;

public sealed record GetChangeRequestsQuery() : IRequest<List<ChangeRequestDto>>;
