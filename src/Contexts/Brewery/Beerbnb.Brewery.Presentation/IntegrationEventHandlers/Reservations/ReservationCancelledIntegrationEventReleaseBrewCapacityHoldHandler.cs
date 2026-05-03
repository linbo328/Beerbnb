using Beerbnb.Brewery.Application.BrewCapacityHolds.CommitBrewCapacityHold;
using Beerbnb.Brewery.Application.BrewCapacityHolds.ReleaseBrewCapacityHold;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Exceptions;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Integration;
using MediatR;

namespace Beerbnb.Brewery.Presentation.IntegrationEventHandlers.Reservations;

internal sealed class ReservationCancelledIntegrationEventCommitBrewCapacityHoldHandler(ISender sender)
    : IntegrationEventHandler<ReservationCancelledIntegrationEvent>
{
    public override async Task Handle(
        ReservationCancelledIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        
        Result result = await sender.Send(new ReleaseBrewCapacityHoldCommand(message.ReservationId), cancellationToken);

        if (result.IsFailure)
        {
            throw new BeerbnbException(nameof(CommitBrewCapacityHoldCommand), result.Error);
        }
    }
}