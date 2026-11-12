using Guidhub.Modules.Accounts.Application.Authentication.Command.AuthenticateWithTelegram;
using MediatR;

namespace Guidhub.Modules.Accounts.Application.Authentication.Command.DevLogin;

public sealed record DevLoginCommand(string Username) : IRequest<AuthenticateWithTelegramResult>;
