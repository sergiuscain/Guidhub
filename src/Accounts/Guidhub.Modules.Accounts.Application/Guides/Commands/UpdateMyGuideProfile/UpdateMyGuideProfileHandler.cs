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
    private const int minLength = 10;
    private const int maxLength = 1000;

    public UpdateMyGuideProfileHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<MyGuideProfileDto> Handle(UpdateMyGuideProfileCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Bio) || request.Bio.Trim().Length < minLength || request.Bio.Trim().Length > maxLength)
            throw new ArgumentException($"Bio must be between {minLength} and {maxLength} characters.");

        if (string.IsNullOrWhiteSpace(request.PaymentDetails) || request.PaymentDetails.Trim().Length < minLength || request.PaymentDetails.Trim().Length > maxLength)
            throw new ArgumentException($"PaymentDetails must be between {minLength} and {maxLength} characters.");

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
