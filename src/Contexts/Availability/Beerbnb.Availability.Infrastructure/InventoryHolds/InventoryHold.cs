using Beerbnb.Common.Domain;

namespace Beerbnb.Availability.Infrastructure.InventoryHolds;

internal sealed class InventoryHold : AggregateRoot<Guid>
{
    public Guid ReservationId { get; set; }

    public Guid ListingId { get; set; }

    public DateOnly CheckIn { get; set; }

    public DateOnly CheckOut { get; set; }

    public int GuestCount { get; set; }

    public InventoryHoldStatus Status { get; set; }

    public string? RejectReason { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime UpdatedOnUtc { get; set; }

    public static InventoryHold CreateRejected(
        Guid reservationId,
        Guid listingId,
        DateOnly checkIn,
        DateOnly checkOut,
        int guestCount,
        string reason)
    {
        var hold = new InventoryHold
        {
            Id = Guid.NewGuid(),
            ReservationId = reservationId,
            ListingId = listingId,
            CheckIn = checkIn,
            CheckOut = checkOut,
            GuestCount = guestCount,
            Status = InventoryHoldStatus.Rejected,
            RejectReason = reason,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        };

        hold.Raise(new InventoryRejectedDomainEvent(
            Guid.NewGuid(),
            DateTime.UtcNow,
            reservationId,
            reason));

        return hold;
    }

    public static InventoryHold CreateHeld(
        Guid reservationId,
        Guid listingId,
        DateOnly checkIn,
        DateOnly checkOut,
        int guestCount)
    {
        var hold = new InventoryHold
        {
            Id = Guid.NewGuid(),
            ReservationId = reservationId,
            ListingId = listingId,
            CheckIn = checkIn,
            CheckOut = checkOut,
            GuestCount = guestCount,
            Status = InventoryHoldStatus.Held,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        };

        hold.Raise(new InventoryHeldDomainEvent(
            Guid.NewGuid(),
            DateTime.UtcNow,
            reservationId,
            hold.Id));

        return hold;
    }

    public void Commit()
    {
        if (Status == InventoryHoldStatus.Committed)
        {
            return;
        }

        Status = InventoryHoldStatus.Committed;
        UpdatedOnUtc = DateTime.UtcNow;

        Raise(new InventoryCommittedDomainEvent(
            Guid.NewGuid(),
            DateTime.UtcNow,
            ReservationId,
            Id));
    }

    public void Release()
    {
        if (Status == InventoryHoldStatus.Released)
        {
            return;
        }

        Status = InventoryHoldStatus.Released;
        UpdatedOnUtc = DateTime.UtcNow;

        Raise(new InventoryReleasedDomainEvent(
            Guid.NewGuid(),
            DateTime.UtcNow,
            ReservationId,
            Id));
    }
}
