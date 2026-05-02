namespace Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;

internal sealed class BrewCapacityHold
{
    public Guid Id { get; set; }

    public Guid ReservationId { get; set; }

    public Guid ListingId { get; set; }

    public DateOnly CheckIn { get; set; }

    public DateOnly CheckOut { get; set; }

    public BrewCapacityHoldStatus Status { get; set; }

    public string? RejectReason { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime UpdatedOnUtc { get; set; }
}
