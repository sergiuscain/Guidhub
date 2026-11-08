using Guidhub.Modules.Accounts.Domain.Users;

namespace Guidhub.Modules.Accounts.Application.Authentication;

public interface ITokenService
{
    string CreateToken(User user, IReadOnlyCollection<string> roles);
}
