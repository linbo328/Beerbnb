using Beerbnb.Common.Application.EventBus;
using Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;
using Beerbnb.Brewery.Infrastructure.Database;
using Beerbnb.Reservation.Integration;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Brewery.Infrastructure.Consumers;

internal sealed class ReservationRequestedIntegrationEventConsumer(
    BreweryDbContext dbContext)
    : IntegrationEventHandler<ReservationRequestedIntegrationEvent>
{
    public override async Task Handle(
        ReservationRequestedIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        bool alreadyHandled = await dbContext.BrewCapacityHolds
            .AnyAsync(x => x.ReservationId == message.ReservationId, cancellationToken);

        if (alreadyHandled)
        {
            return;
        }

        if (!message.BrewSelectionRequired)
        {
            return;
        }

        if (message.Amount < 50)
        {
            dbContext.BrewCapacityHolds.Add(BrewCapacityHold.CreateRejected(
                message.ReservationId,
                message.ListingId,
                message.CheckIn,
                message.CheckOut,
                "brew_unavailable"));

            await dbContext.SaveChangesAsync(cancellationToken);

            return;
        }

        dbContext.BrewCapacityHolds.Add(BrewCapacityHold.CreateHeld(
            message.ReservationId,
            message.ListingId,
            message.CheckIn,
            message.CheckOut));

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
