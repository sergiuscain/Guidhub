using MediatR;

namespace Guidhub.Modules.Geography.Application.Commands.CreateCountry;

public sealed record CreateCountryCommand(string Name, string Code) : IRequest<Guid>;
