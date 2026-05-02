namespace Beerbnb.Common.Domain.ValueObjects;

public sealed class DateTimeRange : ValueObject
{
    public DateTime Start { get; }

    public DateTime End { get; }

    public DateTimeRange(DateTime start, DateTime end)
    {
        if (end < start)
        {
            throw new ArgumentException("End must be greater than or equal to start.", nameof(end));
        }

        Start = start;
        End = end;
    }

    public bool IsEmpty => Start == End;

    public Duration Duration =>
        Duration.FromMinutes((int)(End - Start).TotalMinutes);

    public bool Contains(DateTime dateTime)
    {
        return dateTime >= Start && dateTime <= End;
    }

    public bool Contains(DateTimeRange other)
    {
        if (other is null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        return other.Start >= Start && other.End <= End;
    }

    public bool Overlaps(DateTimeRange other)
    {
        if (other is null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        return Start < other.End && End > other.Start;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Start;
        yield return End;
    }

    public override string ToString() => $"{Start:O} - {End:O}";
}
