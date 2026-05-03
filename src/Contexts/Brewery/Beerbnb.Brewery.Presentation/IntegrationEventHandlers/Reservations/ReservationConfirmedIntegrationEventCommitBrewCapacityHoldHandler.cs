using Beerbnb.Brewery.Application.BrewCapacityHolds.CommitBrewCapacityHold;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Exceptions;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Integration;
using MediatR;

namespace Beerbnb.Brewery.Presentation.IntegrationEventHandlers.Reservations;

internal sealed class ReservationConfirmedIntegrationEventCommitBrewCapacityHoldHandler(ISender sender)
    : IntegrationEventHandler<ReservationConfirmedIntegrationEvent>
{
    public override async Task Handle(
        ReservationConfirmedIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        
        Result result = await sender.Send(new CommitBrewCapacityHoldCommand(message.ReservationId), cancellationToken);

        if (result.IsFailure)
        {
            throw new BeerbnbException(nameof(CommitBrewCapacityHoldCommand), result.Error);
        }
    }
}
