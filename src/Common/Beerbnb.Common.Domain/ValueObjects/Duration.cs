namespace Beerbnb.Common.Domain.ValueObjects;

public class Duration : ValueObject
{
    public int TotalMinutes { get; }

    private Duration(int totalMinutes)
    {
        if (totalMinutes < 0)
            throw new ArgumentException("Duration cannot be negative");
        TotalMinutes = totalMinutes;
    }

    public static Duration FromMinutes(int minutes) => new Duration(minutes);
    public static Duration FromHours(int hours) => new Duration(hours * 60);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return TotalMinutes;
    }

    public override string ToString()
    {
        return $"{TotalMinutes}m";
    }
}
