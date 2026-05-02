namespace Beerbnb.Reservation.Application.Reservations.GetGuestReservations;

public sealed class GuestReservationResponse
{
    public Guid Id { get; init; }
    public Guid ListingId { get; init; }
    public Guid GuestId { get; init; }
    public DateOnly CheckIn { get; init; }
    public DateOnly CheckOut { get; init; }
    public int GuestCount { get; init; }
    public decimal Amount { get; init; }
    public string Status { get; init; } = string.Empty;
    public bool BrewSelectionRequired { get; init; }
    public DateTime CreatedOnUtc { get; init; }
    public DateTime UpdatedOnUtc { get; init; }
}
