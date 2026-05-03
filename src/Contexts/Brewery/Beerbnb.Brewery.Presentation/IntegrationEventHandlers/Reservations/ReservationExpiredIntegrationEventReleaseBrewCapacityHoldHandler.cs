using Beerbnb.Brewery.Application.BrewCapacityHolds.ReleaseBrewCapacityHold;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Exceptions;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Integration;
using MediatR;

namespace Beerbnb.Brewery.Presentation.IntegrationEventHandlers.Reservations;

internal sealed class ReservationExpiredIntegrationEventReleaseBrewCapacityHoldHandler(ISender sender)
    : IntegrationEventHandler<ReservationExpiredIntegrationEvent>
{
    public override async Task Handle(
        ReservationExpiredIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        
        Result result = await sender.Send(new ReleaseBrewCapacityHoldCommand(message.ReservationId), cancellationToken);

        if (result.IsFailure)
        {
            throw new BeerbnbException(nameof(ReleaseBrewCapacityHoldCommand), result.Error);
        }
    }
    
    // public override async Task Handle(
    //     ReservationExpiredIntegrationEvent message,
    //     CancellationToken cancellationToken = default)
    // {
    //     BrewCapacityHold? hold = await dbContext.BrewCapacityHolds
    //         .SingleOrDefaultAsync(x => x.ReservationId == message.ReservationId, cancellationToken);
    //
    //     if (hold is null || hold.Status == BrewCapacityHoldStatus.Released)
    //     {
    //         return;
    //     }
    //
    //     hold.Release();
    //
    //     await dbContext.SaveChangesAsync(cancellationToken);
    // }
}
