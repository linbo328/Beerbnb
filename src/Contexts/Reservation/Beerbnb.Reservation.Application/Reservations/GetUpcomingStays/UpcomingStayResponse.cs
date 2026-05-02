namespace Beerbnb.Reservation.Application.Reservations.GetUpcomingStays;

public sealed class UpcomingStayResponse
{
    public Guid ReservationId { get; init; }
    public Guid ListingId { get; init; }
    public DateOnly CheckIn { get; init; }
    public DateOnly CheckOut { get; init; }
    public int GuestCount { get; init; }
    public decimal Amount { get; init; }
    public string Status { get; init; } = string.Empty;
}
