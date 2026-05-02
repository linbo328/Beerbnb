namespace Beerbnb.Reservation.Infrastructure.Expiry;

internal sealed class ExpiryOptions
{
    public int IntervalInSeconds { get; init; }
    public int PendingTimeoutInSeconds { get; init; }
    public int BatchSize { get; init; }
}
