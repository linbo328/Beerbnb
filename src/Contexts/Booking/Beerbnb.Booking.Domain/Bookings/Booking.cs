using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.Booking.Domain.Bookings;

public sealed class Booking : AggregateRoot<BookingId>
{
    private Booking()
    {
    }

    public Guid CustomerId { get; private set; }
    public Guid ListingId { get; private set; }
    public Guid SiteId { get; private set; }
    public int GuestCount { get; private set; }
    public DateTimeRange StayPeriod { get; private set; } = null!;
    public Money TotalPrice { get; private set; } = null!;
    public Money? SecurityDeposit { get; private set; }
    public BookingStatus Status { get; private set; }

    public static Booking Create(
        Guid customerId,
        Guid listingId,
        Guid siteId,
        int guestCount,
        DateTimeRange stayPeriod,
        Money totalPrice,
        Money? securityDeposit)
    {
        var booking = new Booking
        {
            Id = new BookingId(Guid.NewGuid()),
            CustomerId = customerId,
            ListingId = listingId,
            SiteId = siteId,
            GuestCount = guestCount,
            StayPeriod = stayPeriod,
            TotalPrice = totalPrice,
            SecurityDeposit = securityDeposit,
            Status = BookingStatus.Pending
        };

        booking.Raise(new BookingCreatedDomainEvent(
            booking.Id.Value, customerId, listingId, siteId, stayPeriod.Start, stayPeriod.End));

        return booking;
    }

    public void Confirm()
    {
        if (Status != BookingStatus.Pending)
        {
            return;
        }

        Status = BookingStatus.Confirmed;

        Raise(new BookingConfirmedDomainEvent(Id.Value, ListingId, StayPeriod.Start, StayPeriod.End));
    }

    public void Cancel()
    {
        if (Status is BookingStatus.Cancelled or BookingStatus.Completed)
        {
            return;
        }

        Status = BookingStatus.Cancelled;

        Raise(new BookingCancelledDomainEvent(Id.Value, ListingId, StayPeriod.Start, StayPeriod.End));
    }

    public void MarkCompleted()
    {
        if (Status != BookingStatus.Confirmed)
        {
            return;
        }

        Status = BookingStatus.Completed;

        Raise(new BookingCompletedDomainEvent(Id.Value, CustomerId, ListingId));
    }

    public void MarkNoShow()
    {
        if (Status != BookingStatus.Confirmed)
        {
            return;
        }

        Status = BookingStatus.NoShow;

        Raise(new BookingNoShowDomainEvent(Id.Value, CustomerId, ListingId));
    }
}