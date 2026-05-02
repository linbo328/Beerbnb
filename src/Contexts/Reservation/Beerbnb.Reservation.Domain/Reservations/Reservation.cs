using Beerbnb.Common.Domain;

namespace Beerbnb.Reservation.Domain.Reservations;

public sealed class Reservation : AggregateRoot<Guid>
{
    private Reservation()
    {
    }

    public Guid ListingId { get; private set; }

    public Guid GuestId { get; private set; }

    public DateOnly CheckIn { get; private set; }

    public DateOnly CheckOut { get; private set; }

    public int GuestCount { get; private set; }

    public decimal Amount { get; private set; }

    public ReservationStatus Status { get; private set; }

    public Guid? InventoryHoldId { get; private set; }

    public Guid? BrewHoldId { get; private set; }

    public bool BrewSelectionRequired { get; private set; }

    public decimal RefundedAmount { get; private set; }

    public DateTime? RefundedOnUtc { get; private set; }

    public DateTime CreatedOnUtc { get; private set; }

    public DateTime UpdatedOnUtc { get; private set; }

    public static Result<Reservation> Create(
        Guid listingId,
        Guid guestId,
        DateOnly checkIn,
        DateOnly checkOut,
        int guestCount,
        decimal amount,
        bool brewSelectionRequired)
    {
        if (checkOut <= checkIn)
        {
            return Result.Failure<Reservation>(ReservationErrors.InvalidStayDates);
        }

        if (guestCount <= 0)
        {
            return Result.Failure<Reservation>(ReservationErrors.InvalidGuestCount);
        }

        if (amount <= 0)
        {
            return Result.Failure<Reservation>(ReservationErrors.InvalidAmount);
        }

        var reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            ListingId = listingId,
            GuestId = guestId,
            CheckIn = checkIn,
            CheckOut = checkOut,
            GuestCount = guestCount,
            Amount = amount,
            BrewSelectionRequired = brewSelectionRequired,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow,
            Status = ReservationStatus.Requested
        };

        reservation.Raise(new ReservationRequestedDomainEvent(
            reservation.Id,
            reservation.ListingId,
            reservation.GuestId,
            reservation.CheckIn,
            reservation.CheckOut,
            reservation.GuestCount,
            reservation.Amount,
            reservation.BrewSelectionRequired));

        return reservation;
    }

    public void MarkInventoryHeld(Guid holdId)
    {
        if (IsTerminal())
        {
            return;
        }

        InventoryHoldId = holdId;
        UpdatedOnUtc = DateTime.UtcNow;

        TryMoveToPendingPayment();
    }

    public void MarkBrewHeld(Guid holdId)
    {
        if (IsTerminal())
        {
            return;
        }

        BrewHoldId = holdId;
        UpdatedOnUtc = DateTime.UtcNow;

        TryMoveToPendingPayment();
    }

    public void Cancel(string reason)
    {
        if (IsTerminal())
        {
            return;
        }

        Status = ReservationStatus.Cancelled;
        UpdatedOnUtc = DateTime.UtcNow;
        Raise(new ReservationCancelledDomainEvent(Id, ListingId, GuestId, reason));
    }

    public void Confirm(Guid paymentId, decimal capturedAmount)
    {
        if (IsTerminal() || Status != ReservationStatus.PendingPayment)
        {
            return;
        }

        Status = ReservationStatus.Confirmed;
        UpdatedOnUtc = DateTime.UtcNow;
        Raise(new ReservationConfirmedDomainEvent(Id, ListingId, GuestId, paymentId, capturedAmount));
    }

    public void MarkRefundIssued(decimal amount)
    {
        if (amount <= 0 || Status != ReservationStatus.Cancelled)
        {
            return;
        }

        RefundedAmount = amount;
        RefundedOnUtc = DateTime.UtcNow;
        UpdatedOnUtc = DateTime.UtcNow;
    }

    public void Expire(string reason)
    {
        if (IsTerminal() || Status == ReservationStatus.Confirmed)
        {
            return;
        }

        Status = ReservationStatus.Expired;
        UpdatedOnUtc = DateTime.UtcNow;
        Raise(new ReservationExpiredDomainEvent(Id, ListingId, GuestId, reason));
    }

    private void TryMoveToPendingPayment()
    {
        if (Status is ReservationStatus.PendingPayment or ReservationStatus.Confirmed)
        {
            return;
        }

        if (InventoryHoldId is null)
        {
            Status = ReservationStatus.Holding;
            return;
        }

        if (BrewSelectionRequired && BrewHoldId is null)
        {
            Status = ReservationStatus.Holding;
            return;
        }

        Status = ReservationStatus.PendingPayment;
        Raise(new ReservationPendingPaymentDomainEvent(Id, ListingId, GuestId, Amount));
    }

    private bool IsTerminal() =>
        Status is ReservationStatus.Cancelled or ReservationStatus.Completed or ReservationStatus.Expired;
}
