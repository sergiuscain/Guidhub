using Guidhub.Modules.Geography.Domain.Cities;
using Guidhub.Modules.Geography.Domain.Countries;
using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Geography.Domain.Regions;

public sealed class Region : Entity
{
    public Guid CountryId { get; set; }
    public string Name { get; set; } = default!;
    public string NormalizedName { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public Country Country { get; set; } = default!;
    public ICollection<City> Cities { get; set; } = new List<City>();
}
