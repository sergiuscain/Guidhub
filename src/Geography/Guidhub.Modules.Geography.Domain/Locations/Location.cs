using Guidhub.Modules.Geography.Domain.Cities;
using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Geography.Domain.Locations;

public sealed class Location : Entity
{
    public Guid CityId { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string NormalizedName { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public City City { get; set; } = default!;
}
