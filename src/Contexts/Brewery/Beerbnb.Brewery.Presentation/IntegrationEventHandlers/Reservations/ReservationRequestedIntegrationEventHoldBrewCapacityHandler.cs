using Beerbnb.Brewery.Application.BrewCapacityHolds.HoldBrewCapacity;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Exceptions;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Integration;
using MediatR;

namespace Beerbnb.Brewery.Presentation.IntegrationEventHandlers.Reservations;

internal sealed class ReservationRequestedIntegrationEventHoldBrewCapacityHandler(ISender sender)
    : IntegrationEventHandler<ReservationRequestedIntegrationEvent>
{
    public override async Task Handle(
        ReservationRequestedIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        if (!message.BrewSelectionRequired)
        {
            return;
        }
        
        Result result = await sender.Send(new HoldBrewCapacityCommand(
            message.ReservationId,
            message.ListingId,
            message.CheckIn,
            message.CheckOut,
            message.Amount), cancellationToken);

        if (result.IsFailure)
        {
            throw new BeerbnbException(nameof(HoldBrewCapacityCommand), result.Error);
        }
    }
}
