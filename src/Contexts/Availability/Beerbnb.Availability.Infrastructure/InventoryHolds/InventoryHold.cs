namespace Beerbnb.Availability.Infrastructure.InventoryHolds;

internal sealed class InventoryHold
{
    public Guid Id { get; set; }

    public Guid ReservationId { get; set; }

    public Guid ListingId { get; set; }

    public DateOnly CheckIn { get; set; }

    public DateOnly CheckOut { get; set; }

    public int GuestCount { get; set; }

    public InventoryHoldStatus Status { get; set; }

    public string? RejectReason { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime UpdatedOnUtc { get; set; }
}
