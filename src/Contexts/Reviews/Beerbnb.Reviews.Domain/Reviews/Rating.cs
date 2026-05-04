using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.Reviews.Domain.Reviews;

public sealed class Rating : ValueObject
{
    public Rating(int value)
    {
        if (value is < 1 or > 5)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Rating must be between 1 and 5.");
        }

        Value = value;
    }

    public int Value { get; init; }

    public static implicit operator int(Rating rating) => rating.Value;

    public static explicit operator Rating(int value) => new(value);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value switch
    {
        1 => "★",
        2 => "★★",
        3 => "★★★",
        4 => "★★★★",
        5 => "★★★★★",
        _ => string.Empty
    };
}