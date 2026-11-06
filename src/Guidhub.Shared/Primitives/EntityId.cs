namespace Guidhub.Shared.Primitives;

public readonly record struct EntityId<T>(Guid Value)
{
    public static EntityId<T> New() => new(Guid.NewGuid());
    public static EntityId<T> From(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}
