using Guidhub.Modules.Geography.Application.Common;
using Guidhub.Modules.Geography.Domain.ChangeRequests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Commands.ReviewChangeRequest;

public sealed class ReviewChangeRequestHandler : IRequestHandler<ReviewChangeRequestCommand, Unit>
{
    private readonly IGeographyDbContext _db;
    public ReviewChangeRequestHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(ReviewChangeRequestCommand request, CancellationToken ct)
    {
        GeographyChangeRequest? changeRequest = await _db.GeographyChangeRequests.FirstOrDefaultAsync(r => r.Id == request.RequestId, ct);
        if (changeRequest == null)
            throw new InvalidOperationException("Request not found.");

        changeRequest.Status = request.IsApproved ? GeographyChangeRequestStatus.Approved : GeographyChangeRequestStatus.Rejected;
        changeRequest.ModeratorComment = request.ModeratorComment;
        changeRequest.ReviewedByUserId = request.AdminId;
        changeRequest.ReviewedAt = DateTime.UtcNow;
        changeRequest.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        // TODO: Сообщить пользователю, что его запрос был рассмотрен и одобрен/отклонен.
        return Unit.Value;
    }
}
