using Guidhub.Modules.Geography.Domain.Locations;
using Guidhub.Modules.Geography.Domain.Regions;

namespace Guidhub.Modules.Geography.Domain.Cities;

public sealed class City
{
    public int Id { get; set; }
    public int RegionId { get; set; }
    public string Name { get; set; } = default!;
    public string NormalizedName { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Region Region { get; set; } = default!;
    public ICollection<Location> Locations { get; set; } = new List<Location>();
}
