using Guidhub.Modules.Geography.Domain.Regions;

namespace Guidhub.Modules.Geography.Domain.Countries;

public sealed class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!; // ISO 3166-1 alpha-2
    public bool IsActive { get; set; } = true;

    public ICollection<Region> Regions { get; set; } = new List<Region>();
}
