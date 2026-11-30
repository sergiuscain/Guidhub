using Guidhub.Modules.Geography.Application.Common;
using Guidhub.Modules.Geography.Domain.ChangeRequests;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Commands.ReviewChangeRequest;

public sealed class ReviewChangeRequestHandler : IRequestHandler<ReviewChangeRequestCommand, Unit>
{
    private readonly IGeographyDbContext _db;
    private readonly IPublisher _publisher;

    public ReviewChangeRequestHandler(IGeographyDbContext db, IPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<Unit> Handle(ReviewChangeRequestCommand request, CancellationToken ct)
    {
        GeographyChangeRequest? changeRequest = await _db.GeographyChangeRequests
            .FirstOrDefaultAsync(r => r.Id == request.RequestId, ct);

        if (changeRequest == null)
            throw new KeyNotFoundException("Request not found.");

        changeRequest.Status = request.IsApproved
            ? GeographyChangeRequestStatus.Approved
            : GeographyChangeRequestStatus.Rejected;
        changeRequest.ModeratorComment = request.ModeratorComment;
        changeRequest.ReviewedByUserId = request.AdminId;
        changeRequest.ReviewedAt = DateTime.UtcNow;
        changeRequest.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _publisher.Publish(new GeographyChangeRequestReviewedEvent(
            changeRequest.Id,
            changeRequest.RequestedByUserId,
            changeRequest.ReviewedByUserId.Value,
            request.IsApproved,
            changeRequest.ModeratorComment
        ), ct);

        // TODO: обработчик GeographyChangeRequestReviewedEvent — уведомить пользователя.
        return Unit.Value;
    }
}
