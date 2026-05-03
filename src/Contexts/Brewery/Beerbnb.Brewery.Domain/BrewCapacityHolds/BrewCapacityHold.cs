using Beerbnb.Common.Domain;

namespace Beerbnb.Brewery.Domain.BrewCapacityHolds;

public sealed class BrewCapacityHold : AggregateRoot<Guid>
{
    public Guid ReservationId { get; set; }

    public Guid ListingId { get; set; }

    public DateOnly CheckIn { get; set; }

    public DateOnly CheckOut { get; set; }

    public BrewCapacityHoldStatus Status { get; set; }

    public string? RejectReason { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime UpdatedOnUtc { get; set; }

    public static BrewCapacityHold CreateRejected(
        Guid reservationId,
        Guid listingId,
        DateOnly checkIn,
        DateOnly checkOut,
        string reason)
    {
        var hold = new BrewCapacityHold
        {
            Id = Guid.NewGuid(),
            ReservationId = reservationId,
            ListingId = listingId,
            CheckIn = checkIn,
            CheckOut = checkOut,
            Status = BrewCapacityHoldStatus.Rejected,
            RejectReason = reason,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        };

        hold.Raise(new BrewCapacityRejectedDomainEvent(
            Guid.NewGuid(), 
            DateTime.UtcNow,
            reservationId,
            reason));

        return hold;
    }

    public static BrewCapacityHold CreateHeld(
        Guid reservationId,
        Guid listingId,
        DateOnly checkIn,
        DateOnly checkOut)
    {
        var hold = new BrewCapacityHold
        {
            Id = Guid.NewGuid(),
            ReservationId = reservationId,
            ListingId = listingId,
            CheckIn = checkIn,
            CheckOut = checkOut,
            Status = BrewCapacityHoldStatus.Held,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        };

        hold.Raise(new BrewCapacityHeldDomainEvent(
            Guid.NewGuid(),
            DateTime.UtcNow,
            reservationId,
            hold.Id));

        return hold;
    }

    public void Commit()
    {
        if (Status == BrewCapacityHoldStatus.Committed)
        {
            return;
        }

        Status = BrewCapacityHoldStatus.Committed;
        UpdatedOnUtc = DateTime.UtcNow;

        Raise(new BrewCapacityCommittedDomainEvent(
            Guid.NewGuid(),
            DateTime.UtcNow,
            ReservationId,
            Id));
    }

    public void Release()
    {
        if (Status == BrewCapacityHoldStatus.Released)
        {
            return;
        }

        Status = BrewCapacityHoldStatus.Released;
        UpdatedOnUtc = DateTime.UtcNow;

        Raise(new BrewCapacityReleasedDomainEvent(
            Guid.NewGuid(),
            DateTime.UtcNow,
            ReservationId,
            Id));
    }

    public void Reject(string rejectReason)
    {
        Status = BrewCapacityHoldStatus.Rejected;
        RejectReason = rejectReason;
        UpdatedOnUtc = DateTime.UtcNow;
        
        Raise(new BrewCapacityRejectedDomainEvent(
            Guid.NewGuid(),
            DateTime.UtcNow,
            ReservationId,
            RejectReason));
    }
}
