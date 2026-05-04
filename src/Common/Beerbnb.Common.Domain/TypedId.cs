namespace Beerbnb.Common.Domain;

public abstract record TypedId
{
    protected TypedId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Value cannot be an empty GUID.", nameof(value));
        }

        Value = value;
    }

    public Guid Value { get; init; }

    public static implicit operator Guid(TypedId typedId) => typedId.Value;

    public override string ToString() => Value.ToString();
}