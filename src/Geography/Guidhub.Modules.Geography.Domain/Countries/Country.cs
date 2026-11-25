using Guidhub.Modules.Geography.Domain.Regions;
using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Geography.Domain.Countries;

public sealed class Country : Entity
{
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!; // ISO 3166-1 alpha-2
    public bool IsActive { get; set; } = true;

    public ICollection<Region> Regions { get; set; } = new List<Region>();
}
