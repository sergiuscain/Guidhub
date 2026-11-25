using Guidhub.Modules.Geography.Domain.Locations;
using Guidhub.Modules.Geography.Domain.Regions;
using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Geography.Domain.Cities;

public sealed class City : Entity
{
    public Guid RegionId { get; set; }
    public string Name { get; set; } = default!;
    public string NormalizedName { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public Region Region { get; set; } = default!;
    public ICollection<Location> Locations { get; set; } = new List<Location>();
}
