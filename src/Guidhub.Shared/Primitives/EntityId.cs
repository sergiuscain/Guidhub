namespace Guidhub.Shared.Primitives;

public readonly record struct EntityId<T>(Guid Value)
{
    public static EntityId<T> New()
    {
        return new(Guid.NewGuid());
    }

    public static EntityId<T> From(Guid value)
    {
        return new(value);
    }

    public override string ToString()
    {
        return Value.ToString();
    }
}
