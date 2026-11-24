using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Application.Guides.Queries.GetMyGuideProfile;
using Guidhub.Modules.Accounts.Domain.Guides;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Guides.Commands.UpdateMyGuideProfile;

public sealed class UpdateMyGuideProfileHandler
    : IRequestHandler<UpdateMyGuideProfileCommand, MyGuideProfileDto>
{
    private readonly IAccountsDbContext _db;

    public UpdateMyGuideProfileHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<MyGuideProfileDto> Handle(UpdateMyGuideProfileCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Bio))
            throw new ArgumentException("Bio is required.");

        if (string.IsNullOrWhiteSpace(request.PaymentDetails))
            throw new ArgumentException("PaymentDetails is required.");

        Guide? guide = await _db.Guides
            .FirstOrDefaultAsync(g => g.UserId == request.UserId, ct);

        if (guide is null)
            throw new KeyNotFoundException("Guide profile not found for the current user.");

        guide.UpdateProfile(request.Bio.Trim(), request.PaymentDetails.Trim());
        await _db.SaveChangesAsync(ct);

        return new MyGuideProfileDto(
            guide.Id,
            guide.Bio,
            guide.PaymentDetails,
            guide.SubscriptionTier.ToString(),
            guide.Status.ToString());
    }
}
