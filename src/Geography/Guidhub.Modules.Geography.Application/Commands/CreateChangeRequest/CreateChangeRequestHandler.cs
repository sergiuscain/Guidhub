using Guidhub.Modules.Geography.Application.Common;
using Guidhub.Modules.Geography.Domain.ChangeRequests;
using Guidhub.Shared.Events;
using MediatR;

namespace Guidhub.Modules.Geography.Application.Commands.CreateChangeRequest;

public sealed class CreateChangeRequestHandler : IRequestHandler<CreateChangeRequestCommand, Guid>
{
    private readonly IGeographyDbContext _db;
    private readonly IPublisher _publisher;

    public CreateChangeRequestHandler(IGeographyDbContext db, IPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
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

        await _publisher.Publish(new GeographyChangeRequestCreatedEvent(
            changeRequest.Id,
            changeRequest.RequestedByUserId,
            changeRequest.RequestedText
        ), ct);

        // TODO: обработчик GeographyChangeRequestCreatedEvent — уведомить админов.
        return changeRequest.Id;
    }
}
