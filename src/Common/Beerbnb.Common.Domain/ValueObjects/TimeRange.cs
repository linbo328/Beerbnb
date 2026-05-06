namespace Beerbnb.Common.Domain.ValueObjects;

public class TimeRange : ValueObject
{
    public Time OpenTime { get; init; } = null!;
    public Time CloseTime { get; init; } = null!;

    private TimeRange()
    {
    }

    public TimeRange(Time openTime, Time closeTime)
    {
        if (openTime == null)
            throw new ArgumentNullException(nameof(openTime));
        if (closeTime == null)
            throw new ArgumentNullException(nameof(closeTime));
        
        OpenTime = openTime;
        CloseTime = closeTime;
    }
    
    public static TimeRange NineToFive() => new TimeRange(Time.FromTimeString("09:00"), Time.FromTimeString("17:00"));

    
    public bool IsOvernight => 
        CloseTime.Hour < OpenTime.Hour || 
        (CloseTime.Hour == OpenTime.Hour && CloseTime.Minute <= OpenTime.Minute);

    public bool Contains(DateTime dateTime)
    {
        var time = Time.FromTimeOnly(TimeOnly.FromDateTime(dateTime));
        
        if (!IsOvernight)
        {
            return IsTimeAfterOrEqual(time, OpenTime) && 
                   IsTimeBefore(time, CloseTime);
        }
        
        
        return IsTimeAfterOrEqual(time, OpenTime) || 
               IsTimeBefore(time, CloseTime);
    }

    private bool IsTimeAfterOrEqual(Time time, Time reference)
    {
        return time.Hour > reference.Hour || 
               (time.Hour == reference.Hour && time.Minute >= reference.Minute);
    }

    private bool IsTimeBefore(Time time, Time reference)
    {
        return time.Hour < reference.Hour || 
               (time.Hour == reference.Hour && time.Minute < reference.Minute);
    }

    public Duration GetDuration()
    {
        int totalMinutes;
        if (!IsOvernight)
        {
            totalMinutes = (CloseTime.Hour - OpenTime.Hour) * 60 + 
                           (CloseTime.Minute - OpenTime.Minute);
        }
        else
        {
            totalMinutes = ((24 - OpenTime.Hour) * 60 - OpenTime.Minute) + 
                           (CloseTime.Hour * 60 + CloseTime.Minute);
        }
        return Duration.FromMinutes(totalMinutes);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return OpenTime;
        yield return CloseTime;
    }

    public override string ToString() => $"{OpenTime}-{CloseTime}";
}
