namespace Beerbnb.Common.Domain.ValueObjects;

public class Time : ValueObject
{
    public int Hour { get; init; }
    public int Minute { get; init; }

    private Time()
    {
    }

    public Time(int hour, int minute)
    {
        if (hour < 0 || hour > 23)
            throw new ArgumentException("Hour must be between 0 and 23");
        if (minute < 0 || minute > 59)
            throw new ArgumentException("Minute must be between 0 and 59");
        
        Hour = hour;
        Minute = minute;
    }

    public static Time FromTimeOnly(TimeOnly timeOnly) 
        => new Time(timeOnly.Hour, timeOnly.Minute);
    
    public static Time FromTimeString(string time)
    {
        if (!TimeOnly.TryParseExact(time, "HH:mm", out var timeOnly))
            throw new ArgumentException("Time must be in HH:mm format", nameof(time));

        return FromTimeOnly(timeOnly);
    }

    public TimeOnly ToTimeOnly() => new TimeOnly(Hour, Minute);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Hour;
        yield return Minute;
    }

    public override string ToString() => $"{Hour:D2}:{Minute:D2}";
}