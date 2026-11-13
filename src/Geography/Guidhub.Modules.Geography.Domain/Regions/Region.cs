using Guidhub.Modules.Geography.Domain.Cities;
using Guidhub.Modules.Geography.Domain.Countries;

namespace Guidhub.Modules.Geography.Domain.Regions;

public sealed class Region
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public string Name { get; set; } = default!;
    public string NormalizedName { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Country Country { get; set; } = default!;
    public ICollection<City> Cities { get; set; } = new List<City>();
}
