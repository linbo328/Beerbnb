namespace Beerbnb.Brewery.Domain.BrewCapacityHolds;

public interface IBrewCapacityHoldRepository
{
    Task<BrewCapacityHold?> FindByReservationIdAsync(Guid reservationId, CancellationToken cancellationToken = default);
    
    Task<BrewCapacityHold?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    void Insert(BrewCapacityHold brewCapacityHold);
    
    
}