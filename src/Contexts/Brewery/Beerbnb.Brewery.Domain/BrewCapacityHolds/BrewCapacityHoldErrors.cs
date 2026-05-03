using Beerbnb.Common.Domain;

namespace Beerbnb.Brewery.Domain.BrewCapacityHolds;

public static class BrewCapacityHoldErrors
{
    public static Error AlreadyHeld(Guid reservationId) => Error.Failure("BrewCapacityHold.AlreadyHeld", $"Brew capacity already held for reservation {reservationId}");

    public static Error NotFound(Guid reservationId) => Error.NotFound($"BrewCapacityHold.NotFound", $"Brew capacity not found for reservation {reservationId}");

    public static Error InvalidStatus(Guid requestReservationId, BrewCapacityHoldStatus status) => Error.Failure("BrewCapacityHold.InvalidStatus", $"Brew capacity hold with reservation {requestReservationId} is in status {status}");
}