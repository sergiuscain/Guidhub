using Guidhub.Modules.Geography.Application.Common;
using Guidhub.Modules.Geography.Domain.ChangeRequests;
using MediatR;

namespace Guidhub.Modules.Geography.Application.Commands.CreateChangeRequest;

public sealed class CreateChangeRequestHandler : IRequestHandler<CreateChangeRequestCommand, Guid>
{
    private readonly IGeographyDbContext _db;

    public CreateChangeRequestHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(CreateChangeRequestCommand request, CancellationToken ct)
    {
        GeographyChangeRequest changeRequest = new GeographyChangeRequest
        {
            Id = Guid.NewGuid(),
            RequestedByUserId = request.UserId,
            RequestedText = request.RequestedText,
            Comment = request.Comment,
            Status = GeographyChangeRequestStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.GeographyChangeRequests.Add(changeRequest);
        await _db.SaveChangesAsync(ct);
        // TODO : Publish event
        // TODO : Send notification to admin
        return changeRequest.Id;
    }
}
