// GetPublicGuideProfileQueryHandler.cs
using Guidhub.Modules.Accounts.Application.Common;
using Guidhub.Modules.Accounts.Domain.Guides;
using Guidhub.Modules.Accounts.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Accounts.Application.Guides.Queries.GetPublicGuideProfile;

public sealed class GetPublicGuideProfileQueryHandler
    : IRequestHandler<GetPublicGuideProfileQuery, PublicGuideProfileDto>
{
    private const string NotFoundMessage = "Guide profile not found or not public.";

    private readonly IAccountsDbContext _db;

    public GetPublicGuideProfileQueryHandler(IAccountsDbContext db)
    {
        _db = db;
    }

    public async Task<PublicGuideProfileDto> Handle(
        GetPublicGuideProfileQuery request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
            throw new KeyNotFoundException(NotFoundMessage);

        // Username в БД гарантированно в нижнем регистре (нормализуется при создании/регистрации).
        string normalizedUsername = request.Username.Trim().ToLowerInvariant();

        User? user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.Username == normalizedUsername,
                cancellationToken);

        if (user is null)
            throw new KeyNotFoundException(NotFoundMessage);

        // Публично доступны только активные пользователи с публичным профилем.
        if (!user.IsProfilePublic || user.Status != UserStatus.Active)
            throw new KeyNotFoundException(NotFoundMessage);

        // Публично доступны только активные гиды (Suspended → 404).
        Guide? guide = await _db.Guides
            .AsNoTracking()
            .FirstOrDefaultAsync(
                g => g.UserId == user.Id && g.Status == GuideStatus.Active,
                cancellationToken);

        if (guide is null)
            throw new KeyNotFoundException(NotFoundMessage);

        return new PublicGuideProfileDto(
            Id: user.Id,
            Username: user.Username,
            FullName: user.FullName,
            Bio: guide.Bio,
            PaymentDetails: guide.PaymentDetails,
            SubscriptionTier: guide.SubscriptionTier.ToString());
    }
}
