using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Geography.Domain.Locations;

public sealed class Location : Entity
{
    public int CityId { get; set; }
    public string Name { get; set; } = default!;
    public string NormalizedName { get; set; } = default!;
    public string? Description { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public bool IsActive { get; set; } = true;

    // Навигационное свойство добавим позже, если понадобится
}
