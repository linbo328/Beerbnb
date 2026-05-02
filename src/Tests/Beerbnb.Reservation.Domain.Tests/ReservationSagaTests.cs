using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Domain.Reservations;
using Xunit;
using ReservationAggregate = Beerbnb.Reservation.Domain.Reservations.Reservation;

namespace Beerbnb.Reservation.Domain.Tests;

public class ReservationSagaTests
{
    [Fact]
    public void Should_Move_To_PendingPayment_When_Inventory_And_Brew_Holds_Arrive()
    {
        Result<ReservationAggregate> result = ReservationAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2026, 5, 10),
            new DateOnly(2026, 5, 12),
            2,
            150,
            true);

        Assert.True(result.IsSuccess);

        ReservationAggregate reservation = result.Value;

        reservation.MarkInventoryHeld(Guid.NewGuid());
        reservation.MarkBrewHeld(Guid.NewGuid());

        Assert.Equal(ReservationStatus.PendingPayment, reservation.Status);
    }

    [Fact]
    public void Should_Confirm_From_PendingPayment()
    {
        ReservationAggregate reservation = ReservationAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2026, 5, 10),
            new DateOnly(2026, 5, 12),
            2,
            150,
            false).Value;

        reservation.MarkInventoryHeld(Guid.NewGuid());
        reservation.Confirm(Guid.NewGuid(), 150);

        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
    }

    [Fact]
    public void Should_Expire_When_Not_Confirmed()
    {
        ReservationAggregate reservation = ReservationAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2026, 5, 10),
            new DateOnly(2026, 5, 12),
            2,
            150,
            true).Value;

        reservation.MarkInventoryHeld(Guid.NewGuid());
        reservation.Expire("pending_timeout");

        Assert.Equal(ReservationStatus.Expired, reservation.Status);
    }

    [Fact]
    public void Should_Record_Refund_After_Cancel()
    {
        ReservationAggregate reservation = ReservationAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2026, 5, 10),
            new DateOnly(2026, 5, 12),
            2,
            150,
            false).Value;

        reservation.MarkInventoryHeld(Guid.NewGuid());
        reservation.Cancel("guest_requested");
        reservation.MarkRefundIssued(150);

        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
        Assert.Equal(150, reservation.RefundedAmount);
        Assert.NotNull(reservation.RefundedOnUtc);
    }

    [Fact]
    public void Should_Ignore_Late_PaymentCaptured_After_Cancelled()
    {
        ReservationAggregate reservation = ReservationAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2026, 5, 10),
            new DateOnly(2026, 5, 12),
            2,
            150,
            false).Value;

        reservation.MarkInventoryHeld(Guid.NewGuid());
        reservation.Cancel("payment_failed");
        reservation.Confirm(Guid.NewGuid(), 150);

        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
    }

    [Fact]
    public void Should_Ignore_Late_Hold_After_Expired()
    {
        ReservationAggregate reservation = ReservationAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2026, 5, 10),
            new DateOnly(2026, 5, 12),
            2,
            150,
            true).Value;

        reservation.Expire("pending_timeout");
        reservation.MarkInventoryHeld(Guid.NewGuid());
        reservation.MarkBrewHeld(Guid.NewGuid());

        Assert.Equal(ReservationStatus.Expired, reservation.Status);
        Assert.Null(reservation.InventoryHoldId);
        Assert.Null(reservation.BrewHoldId);
    }

    [Fact]
    public void Should_Ignore_Expire_After_Confirmed()
    {
        ReservationAggregate reservation = ReservationAggregate.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2026, 5, 10),
            new DateOnly(2026, 5, 12),
            2,
            150,
            false).Value;

        reservation.MarkInventoryHeld(Guid.NewGuid());
        reservation.Confirm(Guid.NewGuid(), 150);
        reservation.Expire("pending_timeout");

        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
    }
}
